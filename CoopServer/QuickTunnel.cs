using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using HollowAcre.Net;
using Microsoft.Win32.SafeHandles;

namespace HollowAcre.Server
{
    // Only the explicit dashboard action constructs this object. Stop, room reset and
    // window close tear down the bridge and this exact child process. No service install.
    internal sealed class QuickTunnel : IDisposable
    {
        private const string Digest="6957105acaf646bd45a85f651057bde93738a7124dc41d6324f8abfe530a7264";
        private static readonly Regex InvitePattern=new Regex(@"https://([a-z0-9][a-z0-9-]{1,62})\.trycloudflare\.com(?:[\s/]|$)",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        private readonly Relay room;
        private readonly ServerLog log;
        private readonly string executable, pin;
        private readonly Thread worker;
        private readonly object state=new object();
        private volatile string slug="", failure="";
        private volatile bool registered, stopped;
        private volatile int bridgePort, connectorId;
        private InternetBridge bridge;
        private Process connector;

        internal string Invite { get { return Online ? slug+"#"+pin : ""; } }
        internal bool Online { get { return registered && slug.Length>0 && !stopped && failure.Length==0; } }
        internal string Failure { get { return failure; } }
        internal int Port { get { return bridgePort; } }
        internal int ProcessId { get { return connectorId; } }

        internal QuickTunnel(Relay relay,ServerLog logger,string helperPath=null)
        {
            room=relay; log=logger;
            executable=helperPath??Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"cloudflared.exe");
            pin=NewCode();
            worker=new Thread(Run) { IsBackground=true,Name="Hollow Acre Internet playtest" };
            worker.Start();
        }

        private static string NewCode()
        {
            // Rejection sampling keeps all 100,000,000 strings equally likely, including leading zeros.
            using (var rng=RandomNumberGenerator.Create())
            {
                byte[] data=new byte[4];
                uint random;
                do { rng.GetBytes(data); random=BitConverter.ToUInt32(data,0); } while (random>=4200000000u);
                return (random%100000000u).ToString("D8",CultureInfo.InvariantCulture);
            }
        }
        private bool VerifyHelper()
        {
            if (!File.Exists(executable)) return false;
            using (var hash=SHA256.Create())
            using (var file=File.OpenRead(executable))
            {
                string actual=BitConverter.ToString(hash.ComputeHash(file)).Replace("-","");
                return String.Equals(actual,Digest,StringComparison.OrdinalIgnoreCase);
            }
        }
        private void ReadOutput(object source,DataReceivedEventArgs e)
        {
            if (stopped || String.IsNullOrEmpty(e.Data) || e.Data.Length>8192) return;
            // Never copy the provider's output into the server log or to disk.
            var match=InvitePattern.Match(e.Data);
            if (match.Success) slug=match.Groups[1].Value.ToLowerInvariant();
            if (e.Data.IndexOf("Unregistered tunnel connection",StringComparison.OrdinalIgnoreCase)>=0 ||
                e.Data.IndexOf("Retrying connection in",StringComparison.OrdinalIgnoreCase)>=0) registered=false;
            else if (e.Data.IndexOf("Registered tunnel connection",StringComparison.OrdinalIgnoreCase)>=0) registered=true;
        }
        private void Fail(string message)
        {
            if (stopped) return;
            failure=message;
            log.Add(message);
        }
        private void Run()
        {
            string config=null;
            Process child=null;
            ChildJob job=null;
            try
            {
                if (!Environment.Is64BitOperatingSystem)
                { Fail("Internet play needs 64-bit Windows."); return; }
                if (!VerifyHelper())
                { Fail("Restore the bundled cloudflared.exe to enable Internet play.");return; }
                if (stopped || !room.Running) return;
                // A fresh empty config prevents an installed Cloudflare service or an existing
                // named-tunnel configuration from being used for this temporary room.
                config=Path.GetTempFileName();
                File.WriteAllText(config,"{}\n");
                var info=new ProcessStartInfo(executable) {
                    UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,
                    WorkingDirectory=Path.GetDirectoryName(executable)
                };
                var keys=new ArrayList(info.EnvironmentVariables.Keys);
                foreach (string key in keys)
                    if (key.StartsWith("TUNNEL_",StringComparison.OrdinalIgnoreCase) ||
                        key.StartsWith("CLOUDFLARED_",StringComparison.OrdinalIgnoreCase) ||
                        key.StartsWith("CF_TUNNEL",StringComparison.OrdinalIgnoreCase) ||
                        key.StartsWith("HAC_TEST_",StringComparison.OrdinalIgnoreCase))
                        info.EnvironmentVariables.Remove(key);
                lock (state)
                {
                    if (stopped || !room.Running) return;
                    bridge=new InternetBridge(room,pin);
                    bridgePort=bridge.Port;
                    info.Arguments="tunnel --config \""+config+"\" --no-autoupdate --metrics 127.0.0.1:0 --url http://127.0.0.1:"+bridgePort;
                    job=new ChildJob();
                    child=connector=new Process { StartInfo=info };
                    child.OutputDataReceived+=ReadOutput;
                    child.ErrorDataReceived+=ReadOutput;
                    if (!child.Start()) throw new IOException("Could not start Internet play.");
                    connectorId=child.Id;
                    job.Add(child);
                    child.BeginOutputReadLine();child.BeginErrorReadLine();
                }
                double waiting=Wire.Now;
                bool announced=false;
                while (!stopped && room.Running)
                {
                    if (child.WaitForExit(180))
                    {
                        Fail("Internet room closed. Check your connection and try again.");
                        break;
                    }
                    if (Online)
                    {
                        if (!announced) log.Add("Internet play is active. Share this invite privately.");
                        announced=true;waiting=Wire.Now;
                    }
                    else if (Wire.Now-waiting>70)
                    {
                        Fail("Cloudflare did not connect. Check your network and try again.");
                        break;
                    }
                }
            }
            catch (Exception) { Fail("Internet play could not start. Check the server folder and network."); }
            finally
            {
                lock (state)
                {
                    if (bridge!=null) { bridge.Dispose();bridge=null; }
                    if (child!=null)
                    {
                        try { if (!child.HasExited) child.Kill(); } catch (Exception) { }
                        if (job!=null) { job.Dispose(); job=null; }
                        try { child.WaitForExit(3500); } catch (Exception) { }
                        child.Dispose();
                        connector=null;
                    }
                    if (job!=null) job.Dispose();
                }
                if (config!=null) try { File.Delete(config); } catch (Exception) { }
                registered=false; slug="";
                if (stopped && failure.Length==0) log.Add("Internet play closed. The invite has expired.");
            }
        }
        public void Dispose()
        {
            stopped=true;
            lock (state)
            {
                if (bridge!=null) bridge.Dispose();
                if (connector!=null) try { if (!connector.HasExited) connector.Kill(); } catch (Exception) { }
            }
            if (Thread.CurrentThread!=worker) worker.Join(5000);
        }

        // This Windows job kills only our child if the dashboard is ended forcibly.
        private sealed class ChildJob : IDisposable
        {
            [StructLayout(LayoutKind.Sequential)]
            private struct Limits
            {
                public long PerProcessTime,PerJobTime;
                public uint LimitFlags;
                public UIntPtr MinWorkingSet,MaxWorkingSet;
                public uint ActiveProcessLimit;
                public UIntPtr Affinity;
                public uint PriorityClass,SchedulingClass;
            }
            [StructLayout(LayoutKind.Sequential)]
            private struct ExtendedLimits
            {
                public Limits Basic;
                public ulong ReadOps,WriteOps,OtherOps,ReadBytes,WriteBytes,OtherBytes;
                public UIntPtr ProcessMemoryLimit,JobMemoryLimit,PeakProcessMemoryUsed,PeakJobMemoryUsed;
            }
            [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
            private static extern SafeFileHandle CreateJobObject(IntPtr attributes,string name);
            [DllImport("kernel32.dll",SetLastError=true)]
            private static extern bool SetInformationJobObject(SafeFileHandle job,int infoClass,ref ExtendedLimits info,uint length);
            [DllImport("kernel32.dll",SetLastError=true)]
            private static extern bool AssignProcessToJobObject(SafeFileHandle job,IntPtr process);
            private readonly SafeFileHandle handle;
            internal ChildJob()
            {
                handle=CreateJobObject(IntPtr.Zero,null);
                var limits=new ExtendedLimits();
                limits.Basic.LimitFlags=0x2000; // JOB_OBJECT_LIMIT_KILL_ON_JOB_CLOSE
                if (handle.IsInvalid || !SetInformationJobObject(handle,9,ref limits,(uint)Marshal.SizeOf(typeof(ExtendedLimits))))
                {
                    handle.Dispose();
                    throw new InvalidOperationException("Could not supervise the helper.");
                }
            }
            internal void Add(Process child)
            {
                if (!AssignProcessToJobObject(handle,child.Handle)) throw new InvalidOperationException("Could not supervise the helper.");
            }
            public void Dispose() { handle.Dispose(); }
        }
    }
}
