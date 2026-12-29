using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using System.Runtime.InteropServices;

[assembly: AssemblyTitle("Hollow Acre Server")]
[assembly: AssemblyDescription("Four-player PC co-op host for Hollow Acre")]
[assembly: AssemblyCompany("Hollow Acre")]
[assembly: AssemblyProduct("Hollow Acre")]
[assembly: AssemblyVersion("1.3.0.0")]
[assembly: AssemblyFileVersion("1.3.0.0")]

namespace HollowAcre.Server
{
    internal static class Program
    {
        [DllImport("user32.dll")] private static extern bool SetProcessDPIAware();

        [STAThread]
        private static int Main(string[] args)
        {
            var config=new Settings();
            string logPath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Hollow Acre","Server","server.log");
            bool headless=Array.IndexOf(args,"--headless")>=0;
            int bridgePort=0;
            ServerLog log=null;
            try
            {
                for(int i=0;i<args.Length;i++)
                {
                    switch(args[i])
                    {
                        case "--headless": break;
                        case "--port": config.Port=Int32.Parse(args[++i]); break;
                        case "--bridge-port": bridgePort=Int32.Parse(args[++i]); break;
                        case "--code": config.Code=args[++i]; break;
                        case "--loopback": config.Loopback=true; break;
                        case "--remote": config.Remote=true; break;
                        case "--log": logPath=Path.GetFullPath(args[++i]); break;
                        default: throw new ArgumentException("Unrecognized option. See the server guide for launch options.");
                    }
                }
                log=new ServerLog(logPath);
                config.Validate();
                if (bridgePort!=0 && (!headless || bridgePort<1 || bridgePort>65535 || bridgePort==config.Port || config.Code.Length!=8))
                    throw new ArgumentException("The loopback WebSocket bridge needs headless mode, a distinct port and an 8-digit code.");
                if (headless)
                {
                    using (var relay=new Relay(config,log))
                    using (var exit=new ManualResetEventSlim(false))
                    {
                        AppDomain.CurrentDomain.ProcessExit+=delegate { try { exit.Set(); } catch (ObjectDisposedException) { } };
                        relay.Start();
                        using (var bridge=bridgePort==0 ? null : new InternetBridge(relay,config.Code,bridgePort))
                        {
                            if (bridge!=null) log.Add("Game WebSocket bridge on loopback port "+bridge.Port+".");
                            while (relay.Running && !exit.Wait(1000)) { }
                        }
                    }
                    return 0;
                }
#if !HEADLESS
                SetProcessDPIAware();
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                using (var dashboard=new Dashboard(config,log))
                    Application.Run(dashboard);
                return 0;
#else
                return 2;
#endif
            }
            catch (Exception e)
            {
                string message=e.Message;
                if (e is IndexOutOfRangeException || e is FormatException)
                    message="Check the command-line options in the server guide.";
                if (log!=null) log.Add("Cannot start server. "+message);
                if (!headless) MessageBox.Show(message,"Hollow Acre Server",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return 1;
            }
        }
    }
}
