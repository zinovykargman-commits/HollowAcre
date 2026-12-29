using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace HollowAcre.Usb {
    public sealed class Window:Form {
        readonly Color ink=Color.FromArgb(14,23,26);
        readonly Color light=Color.FromArgb(245,240,219);
        readonly Color amber=Color.FromArgb(247,179,86);
        readonly Color mint=Color.FromArgb(138,230,204);
        readonly Color sub=Color.FromArgb(170,189,187);
        readonly Color slab=Color.FromArgb(31,48,53);
        readonly Session link=new Session();
        readonly Label state,description;
        readonly Button action,browse,again;
        readonly Panel line;
        Device selected;
        bool busy,done,missing;
        public Window() {
            Text="Hollow Acre    /    Quest USB";
            AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new SizeF(96,96);
            BackColor=ink;ClientSize=new Size(616,417);ForeColor=light;
            FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
            Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            Font=new Font("Segoe UI",10,FontStyle.Regular);
            Line("FIELD OPERATIONS    /    UNIT 09",31,22,341,24,10,mint,true);
            Line("QUEST   •   "+Release.Version,402,22,181,24,10,sub,true).TextAlign=ContentAlignment.MiddleRight;
            Line("HOLLOW ACRE",26,43,555,60,30,light,true);
            Line("Install the standalone game on a Quest 2 or 3 over USB.",31,105,560,29,12,sub,false);
            line=new Panel{BackColor=amber,Location=new Point(33,158),Size=new Size(4,101)};Controls.Add(line);
            state=Line("Checking USB",50,149,538,40,16,amber,true);
            description=Line("Looking for Android Platform Tools and a connected headset.",51,194,522,79,11,light,false);
            description.TextAlign=ContentAlignment.TopLeft;
            action=Btn("CHECK USB",33,287,312,52,amber,ink);
            again=Btn("RESCAN",355,287,99,52,slab,light);
            browse=Btn("CHOOSE ADB",464,287,119,52,slab,light);
            var help=Btn("USB setup guide",32,361,131,31,ink,mint);help.TextAlign=ContentAlignment.MiddleLeft;
            Line("Existing game data is kept.",282,362,301,32,10,sub,false).TextAlign=ContentAlignment.MiddleRight;
            browse.Click+=delegate {
                using(var picker=new OpenFileDialog{Title="Choose adb.exe in the official Android platform-tools folder",Filter="Android Debug Bridge|adb.exe",CheckFileExists=true}){
                    if(picker.ShowDialog()==DialogResult.OK){
                        if(!Session.ToolsPresent(picker.FileName)){selected=null;done=missing=false;ShowState("Incomplete Platform Tools","Select adb.exe in the extracted platform-tools folder with its USB libraries.",false);return;}
                        link.Adb=picker.FileName;RefreshHeadset();
                    }
                }
            };
            again.Click+=delegate{RefreshHeadset();};
            help.Click+=delegate{OpenGuide(Session.Help);};
            action.Click+=delegate{
                if(done){Close();return;}
                if(missing){OpenGuide(Session.Tools);return;}
                if(selected==null)RefreshHeadset();
                else Upload();
            };
            FormClosing+=delegate(object sender,FormClosingEventArgs e){if(busy&&e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};
            #if !VERIFY
            Shown+=delegate{RefreshHeadset();};
            #endif
        }
        Label Line(string t,int x,int y,int w,int h,float pt,Color color,bool bold) {
            var l=new Label{Text=t,Location=new Point(x,y),Size=new Size(w,h),Font=new Font("Segoe UI",pt,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=color,TextAlign=ContentAlignment.MiddleLeft,UseMnemonic=false};
            Controls.Add(l);return l;
        }
        Button Btn(string t,int x,int y,int w,int h,Color panel,Color text) {
            var b=new Button{Text=t,Location=new Point(x,y),Size=new Size(w,h),Font=new Font("Segoe UI",10,FontStyle.Bold),FlatStyle=FlatStyle.Flat,BackColor=panel,ForeColor=text,Cursor=Cursors.Hand};
            b.FlatAppearance.BorderSize=0;Controls.Add(b);return b;
        }
        void OpenGuide(string url){
            try{Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
            catch(Exception){MessageBox.Show(this,url,"Open this page in your browser");}
        }
        void Busy(bool value){
            busy=value;action.Enabled=again.Enabled=browse.Enabled=!value;
            if(value)action.Text="PLEASE WAIT";
        }
        void ShowState(string title,string message,bool ready){
            state.Text=title;description.Text=message;
            state.ForeColor=line.BackColor=ready?mint:amber;
            again.Visible=ready&&!done;
            action.Width=again.Visible?again.Left-10-action.Left:browse.Left-10-action.Left;
            action.Text=done?"DONE":missing?"GET PLATFORM TOOLS":ready?"INSTALL HOLLOW ACRE":"CHECK USB";
        }
        async void RefreshHeadset(){
            if(busy)return;
            selected=null;done=missing=false;Busy(true);
            state.Text="Checking USB";description.Text="Looking for a Quest connected by a USB data cable.";
            try{
                if(!Session.ToolsPresent(link.Adb))link.Adb=Session.FindAdb();
                if(string.IsNullOrEmpty(link.Adb)){
                    missing=true;ShowState("Android tools needed","Download Platform Tools for Windows from Google. Extract the ZIP, then choose adb.exe from that folder.",false);return;
                }
                selected=await Task.Run(()=>link.Scan());
                if(link.Multiple)ShowState("More than one Quest","Unplug the other headset, then select Check USB.",false);
                else if(selected!=null)ShowState(selected.Model+" connected", File.Exists(Path.Combine(Session.Home,"HollowAcre.apk"))?
                    "The installer will verify the APK beside this app, then install it on the connected headset.":
                    "The installer will download the signed APK from GitHub, verify it, then install it on the connected headset.",true);
                else if(link.Unauthorized)ShowState("USB approval needed","Put on the Quest, approve USB debugging for this computer and select Check USB. Other Android devices are skipped.",false);
                else ShowState("Waiting for a Quest","Enable developer mode and connect the headset with a USB data cable. Approve USB debugging in the headset, then select Check USB.",false);
            } catch(Exception ex){selected=null;ShowState("Could not check USB",ex.Message,false);}
            finally{Busy(false);}
        }
        async void Upload(){
            if(busy||selected==null)return;
            Busy(true);state.Text="Installing Hollow Acre";
            try {
                await Task.Run(()=>link.Install(selected,t=>BeginInvoke((Action)(()=>description.Text=t))));
                done=true;ShowState("Installed on "+selected.Model,"Version "+Release.Version+" confirmed. Unplug USB and open Hollow Acre from Unknown Sources in the headset's app library.",true);
            }catch(Exception ex){selected=null;ShowState("Install stopped",ex.Message,false);}
            finally{Busy(false);}
        }
        #if VERIFY
        public void InspectForm(string file,int page) {
            Opacity=0;ShowInTaskbar=false;Show();PerformLayout();Application.DoEvents();
            if(page==0)ShowState("Waiting for a Quest","Enable developer mode and connect the headset with a USB data cable. Approve USB debugging in the headset, then select Check USB.",false);
            if(page==1)ShowState("Quest 3 connected","The installer will verify the APK beside this app, then install it on the connected headset.",true);
            if(page==2){missing=true;ShowState("Android tools needed","Download Platform Tools for Windows from Google. Extract the ZIP, then choose adb.exe from that folder.",false);}
            using(var b=new Bitmap(Width,Height)){DrawToBitmap(b,new Rectangle(Point.Empty,Size));b.Save(file,System.Drawing.Imaging.ImageFormat.Png);}
        }
        #else
        [STAThread] static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new Window());}
        #endif
    }
}
