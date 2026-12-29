using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using HollowAcre.Net;

namespace HollowAcre.Server
{
    // A loopback-only, single-purpose WebSocket listener. It has no filesystem route
    // and never proxies an incoming request to another service or to the LAN socket.
    internal sealed class InternetBridge : IDisposable
    {
        private readonly Relay room;
        private readonly string code;
        private readonly TcpListener listener;
        private readonly List<TcpClient> sockets=new List<TcpClient>();
        private volatile bool stopped;
        internal readonly int Port;

        internal InternetBridge(Relay server,string pin,int port=0)
        {
            if (pin==null || pin.Length!=8 || !Wire.ValidCode(pin)) throw new ArgumentException("Internet play needs an 8-digit room code.");
            if (!server.Running) throw new InvalidOperationException("Start the room before opening Internet play.");
            room=server;code=pin;
            listener=new TcpListener(IPAddress.Loopback,port);
            try
            {
                listener.ExclusiveAddressUse=true;
                listener.Start(12);
                Port=((IPEndPoint)listener.LocalEndpoint).Port;
                new Thread(AcceptClients) { IsBackground=true,Name="Hollow Acre room bridge" }.Start();
            }
            catch { listener.Stop();throw; }
        }
        private void AcceptClients()
        {
            double credit=24, stamp=Wire.Now;
            while (!stopped && room.Running)
            {
                try
                {
                    TcpClient socket=listener.AcceptTcpClient();
                    double now=Wire.Now;
                    credit=Math.Min(24,credit+8*(now-stamp));stamp=now;
                    lock (sockets)
                    {
                        if (stopped || !room.Running || sockets.Count>=12 || credit<1)
                        { socket.Close();continue; }
                        credit-=1; sockets.Add(socket);
                    }
                    new Thread(Serve) { IsBackground=true,Name="Hollow Acre Internet peer" }.Start(socket);
                }
                catch (ObjectDisposedException) { break; }
                catch (SocketException) { if (stopped) break; Thread.Sleep(100); }
            }
        }
        private void Serve(object user)
        {
            TcpClient socket=(TcpClient)user;
            try
            {
                socket.NoDelay=true; socket.ReceiveTimeout=6000; socket.SendTimeout=5000;
                IPAddress address;
                using (var channel=WsChannel.Accept(socket.GetStream(),out address))
                    if (!stopped && room.Running) room.ServeInternet(socket,channel,address,code);
            }
            catch (IOException) { }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
            catch (InvalidDataException) { }
            catch (InvalidOperationException) { }
            finally
            {
                try { socket.Close(); } catch (Exception) { }
                lock (sockets) sockets.Remove(socket);
            }
        }
        public void Dispose()
        {
            lock (sockets)
            {
                if (stopped) return;
                stopped=true;
                listener.Stop();
                foreach (var socket in sockets) try { socket.Close(); } catch (Exception) { }
                sockets.Clear();
            }
        }
    }
}
