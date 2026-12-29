// This file compiles into both the Unity client and the PC relay. No Unity or editor dependency.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace HollowAcre.Net
{
    internal static class Wire
    {
        internal const int Port = 27841, Slots = 4, Version = 2;
        internal const int MaxWorld = 98304, MaxAction = 8192, MaxPacket = 102400;
        internal const int PoseBytes = 160, TimeoutMs = 15000;
        internal const uint Magic = 0x52434148; // HACR
        internal const string Query = "HOLLOW-ACRE/1 FIND", Answer = "HOLLOW-ACRE/1 HERE ";
        internal const byte Hello=1, Welcome=2, Join=3, Leave=4, Ready=5, Pose=6, World=7,
                            Action=8, Ping=9, Reject=10, Goodbye=11;
        internal static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);
        internal static readonly byte[] Discovery = Encoding.ASCII.GetBytes(Query);
        internal static readonly double TickSeconds = 1d / Stopwatch.Frequency;
        internal static double Now { get { return Stopwatch.GetTimestamp() * TickSeconds; } }
        internal static int Tick { get { return unchecked((int)(Now * 1000d)); } }

        internal static bool LocalAddress(IPAddress address)
        {
            if (IPAddress.IsLoopback(address)) return true;
            byte[] b = address.GetAddressBytes();
            return b.Length == 4 && (b[0] == 10 || (b[0] == 192 && b[1] == 168) ||
                (b[0] == 172 && b[1] >= 16 && b[1] <= 31) ||
                (b[0] == 169 && b[1] == 254) || (b[0] == 100 && b[1] >= 64 && b[1] <= 127));
        }

        internal static bool ValidCode(string code)
        {
            if (String.IsNullOrEmpty(code)) return true;
            if (code.Length < 4 || code.Length > 8) return false;
            for (int i=0; i<code.Length; ++i) if (code[i] < '0' || code[i] > '9') return false;
            return true;
        }

        internal static string Callsign(string value)
        {
            if (String.IsNullOrEmpty(value)) return "";
            StringBuilder clean = new StringBuilder(16);
            foreach (char c in value)
            {
                if (clean.Length == 16) break;
                if (Char.IsLetterOrDigit(c) || c == ' ' || c == '-' || c == '_') clean.Append(c);
            }
            return clean.ToString().Trim();
        }

        internal static bool ValidKind(string kind)
        {
            if (String.IsNullOrEmpty(kind) || kind.Length > 48) return false;
            for (int i=0; i<kind.Length; ++i)
            {
                char c = kind[i];
                if (!Char.IsLetterOrDigit(c) && c != '_' && c != '-' && c != '.' && c != '/') return false;
            }
            return true;
        }

        internal static void Check(bool condition)
        {
            if (!condition) throw new InvalidDataException("Invalid room packet.");
        }

        // Four-byte little-endian body length precedes a one-byte operation and its payload.
        internal static byte[] Packet(byte op, Action<BinaryWriter> body = null, int capacity = 48)
        {
            using (var stream = new MemoryStream(capacity))
            using (var writer = new BinaryWriter(stream, Utf8))
            {
                writer.Write(0);
                writer.Write(op);
                if (body != null) body(writer);
                int length = checked((int)stream.Position - 4);
                Check(length > 0 && length <= MaxPacket);
                stream.Position = 0;
                writer.Write(length);
                return stream.ToArray();
            }
        }

        internal static void Text(BinaryWriter writer, string text, int maxBytes)
        {
            byte[] bytes = Utf8.GetBytes(text ?? "");
            Check(bytes.Length <= maxBytes);
            writer.Write(bytes.Length);
            writer.Write(bytes);
        }

        internal static string Text(BinaryReader reader, int maxBytes)
        {
            int size = reader.ReadInt32();
            Check(size >= 0 && size <= maxBytes && size <= Remaining(reader));
            return size == 0 ? "" : Utf8.GetString(reader.ReadBytes(size));
        }

        internal static int Remaining(BinaryReader reader)
        {
            return checked((int)(reader.BaseStream.Length - reader.BaseStream.Position));
        }

        internal static BinaryReader Reader(byte[] frame)
        {
            return new BinaryReader(new MemoryStream(frame, 5, frame.Length - 5, false), Utf8);
        }

        internal static void End(BinaryReader reader) { Check(Remaining(reader) == 0); }

        internal static void ReadExact(Stream stream, byte[] data, int start, int length)
        {
            int end = start + length;
            while (start < end)
            {
                int n = stream.Read(data, start, end-start);
                if (n <= 0) throw new EndOfStreamException();
                start += n;
            }
        }

        internal static byte[] Read(Stream stream, byte[] header, int limit = MaxPacket)
        {
            ReadExact(stream, header, 0, 4);
            int count = header[0] | (header[1]<<8) | (header[2]<<16) | (header[3]<<24);
            Check(count > 0 && count <= limit);
            byte[] frame = new byte[count + 4];
            Buffer.BlockCopy(header, 0, frame, 0, 4);
            ReadExact(stream, frame, 4, count);
            return frame;
        }
    }

    // Do not let a suspended headset stall the room. Only unsent pose and world updates
    // supersede older updates. Actions, roster changes and readiness stay ordered and reliable.
    internal sealed class FrameQueue
    {
        private readonly LinkedList<byte[]> queue = new LinkedList<byte[]>();
        private readonly LinkedListNode<byte[]>[] latest = new LinkedListNode<byte[]>[Wire.Slots+1];
        private int bytes;
        private bool closed;

        private static int Key(byte[] frame)
        {
            if (frame[4] == Wire.Pose && frame.Length > 5 && frame[5] < Wire.Slots) return frame[5];
            return frame[4] == Wire.World ? Wire.Slots : -1;
        }

        internal bool Enqueue(byte[] frame)
        {
            lock (queue)
            {
                if (closed) return false;
                int key = Key(frame);
                if (key >= 0 && latest[key] != null)
                {
                    bytes -= latest[key].Value.Length;
                    queue.Remove(latest[key]);
                    latest[key] = null;
                }
                if (queue.Count >= 256 || bytes + frame.Length > 1048576) return false;
                var node = queue.AddLast(frame);
                if (key >= 0) latest[key] = node;
                bytes += frame.Length;
                Monitor.Pulse(queue);
                return true;
            }
        }

        internal byte[] Take(int waitMs = 0)
        {
            lock (queue)
            {
                if (waitMs > 0 && queue.Count == 0 && !closed) Monitor.Wait(queue, waitMs);
                if (queue.Count == 0) return null;
                byte[] frame = queue.First.Value;
                queue.RemoveFirst();
                bytes -= frame.Length;
                int key = Key(frame);
                if (key >= 0) latest[key] = null;
                return frame;
            }
        }

        internal void Close()
        {
            lock (queue) { closed = true; Monitor.PulseAll(queue); }
        }
    }
}
