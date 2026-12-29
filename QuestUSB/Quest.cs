using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace HollowAcre.Usb
{
    internal sealed class Device {
        public string Serial, Model;
    }
    internal sealed class Session {
        public static readonly string Home=AppDomain.CurrentDomain.BaseDirectory;
        public const string Tools="https://developer.android.com/tools/releases/platform-tools";
        public const string Help="https://developers.meta.com/vr/documentation/native/android/ts-adb/";
        public string Adb;
        public bool Unauthorized, Multiple;
        public Func<string,string> Run;
        public Session() { Run=Execute; }

        public static bool ToolsPresent(string path) {
            if (string.IsNullOrWhiteSpace(path)||!Path.IsPathRooted(path)||!File.Exists(path))return false;
            return Path.GetFileName(path).Equals("adb.exe",StringComparison.OrdinalIgnoreCase)
                && File.Exists(Path.Combine(Path.GetDirectoryName(path),"AdbWinApi.dll"))
                && File.Exists(Path.Combine(Path.GetDirectoryName(path),"AdbWinUsbApi.dll"));
        }
        public static string FindAdb(){
            var paths=new List<string>();
            foreach(string variable in new[]{"ANDROID_SDK_ROOT","ANDROID_HOME"}){
                var root=Environment.GetEnvironmentVariable(variable);
                if(!string.IsNullOrWhiteSpace(root))paths.Add(Path.Combine(root,"platform-tools","adb.exe"));
            }
            var local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            paths.Add(Path.Combine(local,@"Android\Sdk\platform-tools\adb.exe"));
            var programFiles=Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            var hub=Path.Combine(programFiles,@"Unity\Hub\Editor");
            if(Directory.Exists(hub))
                foreach(string editor in Directory.GetDirectories(hub).OrderByDescending(x=>x))
                    paths.Add(Path.Combine(editor,@"Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe"));
            var installed=paths.FirstOrDefault(ToolsPresent);
            if(installed!=null)return installed;
            // Local build workspace only. A downloaded copy cannot select an arbitrary sibling executable.
            var dir=Path.GetFullPath(Path.Combine(Home,@"..\work\BuildKit\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools"));
            var bundled=Path.Combine(dir,"adb.exe");
            if(ToolsPresent(bundled)&&Matches(bundled,"B4A6B455702684652CCCF7B46258B29E653538904359A58FD4931CF3EF286B3F")
                &&Matches(Path.Combine(dir,"AdbWinApi.dll"),"C1D653030B4BDE65D3E07E4D0B0979E17BE56DF1436CDD15528630F27808050D")
                &&Matches(Path.Combine(dir,"AdbWinUsbApi.dll"),"0710E894D9B40F71A670C13C694079D564C92C1279DA382CFE4850983AAEBE1B"))return bundled;
            return null;
        }
        string Execute(string args) {
            var start=new ProcessStartInfo(Adb,args){WorkingDirectory=Path.GetDirectoryName(Adb),
                UseShellExecute=false,RedirectStandardOutput=true, RedirectStandardError=true,CreateNoWindow=true};
            using(var process=Process.Start(start)){
                var output=process.StandardOutput.ReadToEndAsync();
                var err=process.StandardError.ReadToEndAsync();
                if(!process.WaitForExit(args.Contains(" install ")?175000:19000)){
                    try {process.Kill();}catch(InvalidOperationException){}
                    throw new IOException("USB timed out. Reconnect your headset and try again.");
                }
                string log=output.Result.Trim();
                if(process.ExitCode!=0){
                    string all=log+" "+err.Result;
                    if(all.Contains("INSTALL_FAILED_UPDATE_INCOMPATIBLE"))throw new IOException("The installed copy has a different signing key. No data was removed.");
                    if(all.Contains("INSTALL_FAILED_VERSION_DOWNGRADE"))throw new IOException("A newer version is installed. Use the latest release.");
                    if(all.Contains("INSTALL_FAILED_INSUFFICIENT_STORAGE"))throw new IOException("Your Quest needs more free storage.");
                    if(all.Contains("INSTALL_FAILED_USER_RESTRICTED"))throw new IOException("Horizon OS declined the installation. Check the active account and developer settings.");
                    throw new IOException("ADB could not finish. Check the cable, USB permission and headset storage.");
                }
                return log;
            }
        }
        public Device Scan(){
            Unauthorized=Multiple=false;
            Device result=null;
            string[] lines=Run("devices -l").Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries);
            foreach(string line in lines){
                var fields=Regex.Split(line.Trim(),@"\s+");
                if(fields.Length<2||!Regex.IsMatch(fields[0],@"\A[A-Za-z0-9][A-Za-z0-9_-]{2,95}\z")
                    || fields[0].StartsWith("emulator-") || fields[0].StartsWith("adb-"))continue;
                if(fields[1]=="unauthorized"){Unauthorized=true;continue;}
                if(fields[1]!="device")continue;
                // Skip other Android devices when ADB has already identified the model.
                var model=fields.FirstOrDefault(s=>s.StartsWith("model:"));
                if(model!=null&&model.IndexOf("quest",StringComparison.OrdinalIgnoreCase)<0)continue;
                string prefix="-s "+fields[0]+" shell getprop ro.product.";
                var product=Run(prefix+"model").Trim();
                if(!Regex.IsMatch(product,@"\A(?:(?:Meta|Oculus) )?Quest ?(?:2|3S?)\z",RegexOptions.IgnoreCase))continue;
                var maker=Run(prefix+"manufacturer").Trim();
                if(!Regex.IsMatch(maker,@"\A(?:Meta|Oculus|Meta Platforms(?: Technologies)?(?:,? Inc\.?)?)\z",RegexOptions.IgnoreCase))continue;
                if(result!=null){Multiple=true;return null;}
                result=new Device{Serial=fields[0],Model=product};
            }
            return result;
        }
        public static bool Check(string file){return Matches(file,Release.Digest);}
        static bool Matches(string file,string expected){
            using(var digest=SHA256.Create())
            using(var stream=File.OpenRead(file)){
                var value=BitConverter.ToString(digest.ComputeHash(stream)).Replace("-","");
                return value.Equals(expected,StringComparison.OrdinalIgnoreCase);
            }
        }
        public void Install(Device chosen, Action<string> status){
            if(chosen==null)throw new IOException("Select a connected Quest first.");
            string file=Path.Combine(Home,"HollowAcre.apk");
            string temporary=null;
            try {
                if(!File.Exists(file)){
                    status("Downloading the signed Quest build from GitHub...");
                    temporary=Path.Combine(Path.GetTempPath(),"HollowAcre-"+Guid.NewGuid().ToString("N")+".apk");
                    file=temporary;
                    // Legacy .NET Framework executables can otherwise negotiate only obsolete protocols.
                    // Honor modern system defaults and use TLS 1.2 when a legacy default is active.
                    if((int)ServicePointManager.SecurityProtocol!=0)
                        ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
                    using(var client=new WebClient()) {
                        client.Headers.Add(HttpRequestHeader.UserAgent,"HollowAcre-USB/"+Release.Version);
                        client.DownloadFile("https://github.com/zinovykargman-commits/HollowAcre/releases/download/v"+Release.Version+"/HollowAcre.apk",file);
                    }
                }
                status("Checking the APK and confirming the same headset...");
                if(!Check(file))throw new IOException("The APK does not match this release. Download both files from the same GitHub release.");
                Device now=Scan();
                if(now==null||now.Serial!=chosen.Serial||now.Model!=chosen.Model)
                    throw new IOException("The connected headset changed. Check USB again.");
                status("Installing on "+now.Model+". Leave the cable connected.");
                var response=Run("-s "+now.Serial+" install -r \""+file+"\"");
                if(!Regex.IsMatch(response,@"(?m)^Success\s*$"))throw new IOException("ADB did not confirm installation. Check the headset.");
                var info=Run("-s "+now.Serial+" shell dumpsys package com.nightsurvey.hollowacre");
                if(!Regex.IsMatch(info,@"(?m)^\s*versionName="+Regex.Escape(Release.Version)+@"\s*$"))
                    throw new IOException("Installation finished, but the version could not be confirmed.");
            } finally {
                if(temporary!=null&&File.Exists(temporary))File.Delete(temporary);
            }
        }
    }
}
