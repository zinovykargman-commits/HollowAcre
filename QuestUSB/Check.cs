#if VERIFY
using System;
using System.IO;
using System.Windows.Forms;
namespace HollowAcre.Usb {
    static class Checks {
        static int count;
        static void Assert(bool ok,string label){if(!ok)throw new Exception("Check failed "+label); count++;}
        [STAThread] public static void Main(string[] args){
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var usb=new Session();
            string listing="",model="Quest 3",brand="Oculus";int writes=0;
            usb.Run=delegate(string cmd){
                if(cmd=="devices -l")return listing;
                if(cmd.Contains("cube"))throw new Exception("Unexpected call on an unrelated device");
                if(cmd.EndsWith("ro.product.model"))return model;
                if(cmd.EndsWith("manufacturer"))return brand;
                if(cmd.StartsWith("-s q123 install -r \"")){writes++;return "Performing Streamed Install\r\nSuccess\r\n";}
                if(cmd.StartsWith("-s q123 shell dumpsys package "))return "   versionName="+Release.Version+"\r\n";
                throw new Exception("Unexpected test command");
            };
            Assert(usb.Scan()==null,"no USB");
            listing="cube device product:RG model:RG_CUBE\n";
            Assert(usb.Scan()==null,"no unrelated Android device");
            listing+="q123 unauthorized\n";
            Assert(usb.Scan()==null&&usb.Unauthorized,"requires device approval");
            listing="cube device model:RG_CUBE\nq123 device model:Quest_3\n";
            var quest=usb.Scan();Assert(quest.Serial=="q123","one compatible");
            model="Quest 2";Assert(usb.Scan().Model==model,"Quest 2");
            model="Quest 3S";brand="Meta";Assert(usb.Scan().Model==model,"Quest 3S");
            brand="Generic";Assert(usb.Scan()==null,"manufacturer mismatch");
            brand="Meta";model="Quest 3";listing+="q456 device model:Quest_3\n";
            Assert(usb.Scan()==null&&usb.Multiple,"reject ambiguous pair");
            listing="127.0.0.1:5555 device model:Quest_3\nemulator-5554 device model:Quest_3\nq7;7 device\n";
            Assert(usb.Scan()==null,"local serial filter");
            Assert(Session.Check(args[0]),"APK digest");
            Assert(!Session.Check(Application.ExecutablePath),"mismatching file");
            string local=Path.Combine(Session.Home,"HollowAcre.apk");
            File.Copy(args[0],local,false);
            try{
                listing="q999 device model:Quest_3\n";
                bool blocked=false;
                try{usb.Install(quest,t=>{});}catch(IOException){blocked=true;}
                Assert(blocked&&writes==0,"device changed");
                listing="q123 device model:Quest_3\ncube device model:RG_CUBE\n";
                usb.Install(quest,t=>{});Assert(writes==1,"only named approved Quest, preserve existing package");
            } finally { File.Delete(local); }
            for(int i=0;i<3;i++)using(var w=new Window())w.InspectForm(Path.Combine(Session.Home,"setup-"+i+".png"),i);
            Console.WriteLine("USB fixture checks passed "+count);
        }
    }
}
#endif
