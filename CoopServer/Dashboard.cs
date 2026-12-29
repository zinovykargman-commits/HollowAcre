using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;
using HollowAcre.Net;

namespace HollowAcre.Server
{
    internal static class Style
    {
        internal static readonly Color Base=Hex(0x111716), Panel=Hex(0x1A2221), Line=Hex(0x33403D),
            Text=Hex(0xF1F2E9), Muted=Hex(0xABBAB4), Dim=Hex(0x7D918A), Gold=Hex(0xF1B85C),
            Green=Hex(0x94D5AE), Danger=Hex(0xF29A80), Field=Hex(0x131A19);
        internal static Color Hex(int h) { return Color.FromArgb((h>>16)&255,(h>>8)&255,h&255); }

        internal static void Fill(Graphics g,Color color,float x,float y,float w,float h)
        {
            using (var b=new SolidBrush(color)) g.FillRectangle(b,x,y,w,h);
        }
        internal static void LineAt(Graphics g,Color color,float x1,float y1,float x2,float y2,float stroke=1)
        {
            using (var pen=new Pen(color,stroke)) g.DrawLine(pen,x1,y1,x2,y2);
        }
        internal static void Dot(Graphics g,Color color,float x,float y,float radius)
        {
            using (var b=new SolidBrush(color)) g.FillEllipse(b,x-radius,y-radius,radius*2,radius*2);
        }
        internal static void TextAt(Graphics g,string text,float x,float y,float width,float height,
                                    float size,Color color,bool bold=false,string family="Segoe UI",
                                    StringAlignment alignment=StringAlignment.Near)
        {
            using (var font=new Font(family,size,bold ? FontStyle.Bold : FontStyle.Regular,GraphicsUnit.Pixel))
            using (var brush=new SolidBrush(color))
            using (var format=new StringFormat(StringFormatFlags.NoWrap))
            {
                format.Alignment=alignment; format.LineAlignment=StringAlignment.Center;
                format.Trimming=StringTrimming.EllipsisCharacter;
                g.DrawString(text,font,brush,new RectangleF(x,y,width,height),format);
            }
        }
        internal static void Small(Graphics g,string text,float x,float y,float width,Color color,bool right=false)
        {
            TextAt(g,text,x,y,width,21,13,color,true,"Consolas",right?StringAlignment.Far:StringAlignment.Near);
        }
        internal static void Badge(Graphics g,float cx,float cy,float size,Color ink)
        {
            var transform=g.Save();
            g.TranslateTransform(cx,cy);g.ScaleTransform(size/64,size/64);
            using (var pen=new Pen(ink,2.6f))
            {
                pen.LineJoin=LineJoin.Round;
                for(int i=0;i<4;i++)
                {
                    g.DrawArc(pen,-28,-28,56,56,7,76);
                    g.DrawLine(pen,0,-32,0,-24);
                    g.RotateTransform(90);
                }
                g.DrawLines(pen,new[]{new PointF(-20,0),new PointF(-12,-11),new PointF(0,-17),new PointF(12,-11),new PointF(20,0)});
                g.DrawLines(pen,new[]{new PointF(-15,-5),new PointF(-15,12),new PointF(15,12),new PointF(15,-5)});
                g.DrawRectangle(pen,-7,-3,14,15);
                g.DrawLine(pen,-7,-3,7,12);g.DrawLine(pen,7,-3,-7,12);
                g.DrawLine(pen,-3,-9,3,-9);
                g.DrawLine(pen,-8,17,8,17);
            }
            g.Restore(transform);
        }
        internal static void Contours(Graphics g,float x,float y,float width,float height)
        {
            var previous=g.Save();
            g.SetClip(new RectangleF(x,y,width,height));
            using (var pen=new Pen(Color.FromArgb(22,142,179,158),1.05f))
            {
                for (int n=0; n<24; ++n)
                {
                    PointF[] points=new PointF[80];
                    for (int i=0;i<points.Length;i++)
                    {
                        double t=i*Math.PI*2/points.Length;
                        double r=27+n*7.2+9*Math.Sin(t*3+n*0.04)+5*Math.Cos(t*5);
                        float px=(float)(r*Math.Cos(t)*1.54+17*Math.Cos(2*t+0.4));
                        float py=(float)(r*Math.Sin(t)*0.63+13*Math.Cos(t*2+0.66));
                        points[i]=new PointF(x+width*.50f+px,y+height*.71f+py-px*.31f);
                    }
                    g.DrawClosedCurve(pen,points);
                }
            }
            using (var mask=new LinearGradientBrush(new PointF(x,y),new PointF(x+width,y),Base,Base))
            {
                var fade=new ColorBlend(4);
                fade.Positions=new[]{0f,.28f,.72f,1f};
                fade.Colors=new[]{Base,Color.FromArgb(0,Base),Color.FromArgb(0,Base),Base};
                mask.InterpolationColors=fade;
                g.FillRectangle(mask,x,y,width,height);
            }
            g.Restore(previous);
        }
    }

    internal sealed class ActionButton : Button
    {
        internal enum Appearance { Normal, Gold, Stop, Quiet }
        internal Appearance Mode;
        private bool hover,pressed;
        internal ActionButton(string label,Appearance mode)
        {
            Text=label; AccessibleName=label; Cursor=Cursors.Hand;
            FlatStyle=FlatStyle.Flat; FlatAppearance.BorderSize=0;
            SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint,true);
            Mode=mode;
        }
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e);hover=true;Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e);hover=false;pressed=false;Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e);pressed=true;Invalidate(); }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e);pressed=false;Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g=e.Graphics;
            g.TextRenderingHint=TextRenderingHint.ClearTypeGridFit;
            g.SmoothingMode=SmoothingMode.AntiAlias;
            Color background=Mode==Appearance.Gold ? Style.Gold : Mode==Appearance.Stop ? Style.Hex(0x302522) :
                Mode==Appearance.Quiet ? Style.Panel : Style.Hex(0x293431);
            Color foreground=Mode==Appearance.Gold ? Style.Base :
                Mode==Appearance.Stop ? Style.Danger : Mode==Appearance.Quiet ? Style.Gold : Style.Text;
            if (Enabled && hover) background=ControlPaint.Light(background,.10f);
            if (Enabled && pressed) background=ControlPaint.Dark(background,.09f);
            if (!Enabled) { background=Style.Line; foreground=Style.Dim; }
            g.Clear(background);
            if (Mode!=Appearance.Gold)
                using (var edge=new Pen(Mode==Appearance.Stop ? Style.Hex(0x654539) : Style.Line))
                    g.DrawRectangle(edge,0,0,Width-1,Height-1);
            float unit=Height/(Mode==Appearance.Quiet ? 27f : 40f);
            Style.TextAt(g,Text,2,0,Width-4,Height,Math.Max(11f,14*unit),foreground,true,"Segoe UI",StringAlignment.Center);
            if (Focused && ShowFocusCues)
                ControlPaint.DrawFocusRectangle(g,new Rectangle(4,4,Width-8,Height-8),foreground,background);
        }
    }

    internal sealed class Dashboard : Form
    {
        internal const int DesignWidth=860, DesignHeight=692;
        private readonly float scale;
        private Settings settings;
        private readonly ServerLog log;
        private Relay relay;
        private string[] addresses;
        private int selected;
        private readonly ActionButton copy,cycle,configure,toggle,internet,copyInvite;
        private QuickTunnel tunnel;
        private string internetError="";
        private readonly Timer timer;
        private string notice="",error="";
        private double noticeUntil;
        private long lastBytes;
        private double lastMeasure,throughput;
        private readonly float[] graph=new float[66];
        private bool started;
        internal Relay Host { get { return relay; } }

        internal Dashboard(Settings initial,ServerLog output,float forcedScale=0)
        {
            Text="Hollow Acre  /  PC Server";
            settings=initial.Copy(); log=output;
            DoubleBuffered=true; BackColor=Style.Base; ForeColor=Style.Text;
            FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
            StartPosition=FormStartPosition.CenterScreen;
            AutoScaleMode=AutoScaleMode.None;
            using (var g=CreateGraphics())
                scale=forcedScale>0 ? forcedScale : Math.Max(.78f,Math.Min(Math.Min(g.DpiX/96f,2f),
                    Math.Min((Screen.PrimaryScreen.WorkingArea.Width-32f)/DesignWidth,
                        (Screen.PrimaryScreen.WorkingArea.Height-60f)/DesignHeight)));
            ClientSize=new Size(S(DesignWidth),S(DesignHeight));
            Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            copy=AddButton("Copy LAN address",ActionButton.Appearance.Normal,48,212,313,40,CopyAddress);
            cycle=AddButton("Next IP",ActionButton.Appearance.Quiet,287,128,74,27,delegate {
                selected=(selected+1)%addresses.Length; noticeUntil=0; Invalidate();
            });
            copyInvite=AddButton("Copy invite",ActionButton.Appearance.Gold,506,476,145,40,CopyInvite);
            internet=AddButton("Start Internet playtest",ActionButton.Appearance.Gold,586,476,226,40,Internet);
            configure=AddButton("Room settings",ActionButton.Appearance.Normal,506,576,154,40,Configure);
            toggle=AddButton("Stop server",ActionButton.Appearance.Stop,674,576,158,40,Toggle);
            timer=new Timer { Interval=500 };
            timer.Tick+=delegate { RefreshStatus(); };
            FormClosing+=ClosingRoom;
        }
        private int S(float v) { return (int)Math.Round(scale*v); }
        private ActionButton AddButton(string label,ActionButton.Appearance mode,int x,int y,int w,int h,EventHandler click)
        {
            var button=new ActionButton(label,mode) { Bounds=new Rectangle(S(x),S(y),S(w),S(h)) };
            button.Click+=click; Controls.Add(button); return button;
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e); BeginHosting(); timer.Start();
        }
        internal void BeginHosting()
        {
            if (started) return;
            started=true;
            addresses=Relay.Addresses(settings.Loopback);
            selected=0; error=""; noticeUntil=0; lastBytes=0; throughput=0; lastMeasure=Wire.Now;
            Array.Clear(graph,0,graph.Length);
            try
            {
                relay=new Relay(settings,log);
                relay.Start();
            }
            catch (Exception ex)
            {
                if (relay!=null) relay.Dispose();
                relay=null;started=false;
                var socket=ex as SocketException;
                error=socket!=null && socket.SocketErrorCode==SocketError.AddressAlreadyInUse
                    ? "Port "+settings.Port+" is in use. Close the other host or choose a different port."
                    : "Cannot host. Check the port in Room settings.";
                log.Add(error);
            }
            RefreshStatus();
        }
        private void StopHosting()
        {
            CloseInternet();internetError="";
            if (relay!=null) relay.Dispose();
            relay=null; started=false; noticeUntil=0; RefreshStatus();
        }
        private void ClosingRoom(object sender,FormClosingEventArgs e)
        {
            if (e.CloseReason==CloseReason.UserClosing && !ConfirmStop()) {e.Cancel=true; return;}
            timer.Stop(); StopHosting();
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (timer!=null) timer.Dispose();
                CloseInternet();
                if (relay!=null) relay.Dispose();
            }
            base.Dispose(disposing);
        }
        private bool ConfirmStop()
        {
            return relay==null || relay.Status().Count==0 ||
                MessageBox.Show(this,"Stopping this room disconnects the squad and clears the current mission. Continue?",
                    "End the session?",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;
        }
        private void Toggle(object sender,EventArgs e)
        {
            if (started) { if (ConfirmStop()) StopHosting(); }
            else BeginHosting();
        }
        private void Configure(object sender,EventArgs e)
        {
            using (var dialog=new ConfigureRoom(settings))
            {
                if (dialog.ShowDialog(this)!=DialogResult.OK) return;
                var next=dialog.Result;
                if (next.Port==settings.Port && next.Code==settings.Code && next.Remote==settings.Remote) return;
                if (!ConfirmStop()) return;
                StopHosting(); settings=next; BeginHosting();
            }
        }
        private void CopyAddress(object sender,EventArgs e)
        {
            if (!started || addresses==null) return;
            try
            {
                Clipboard.SetText(addresses[selected]+":"+settings.Port);
                notice="Address copied"+(settings.Code.Length>0 ? ". Share the room code separately." : ".");
            }
            catch (Exception) { notice="Clipboard unavailable. Enter the address shown above."; }
            noticeUntil=Wire.Now+3;
            RefreshStatus();
        }
        private void CloseInternet()
        {
            if (tunnel!=null) tunnel.Dispose();
            tunnel=null;noticeUntil=0;
        }
        private void Internet(object sender,EventArgs e)
        {
            internetError="";noticeUntil=0;
            if (tunnel!=null) CloseInternet();
            else if (relay!=null && relay.Running)
            {
                try { tunnel=new QuickTunnel(relay,log); }
                catch (Exception) { internetError="Could not start Internet play. Check the server folder."; }
            }
            RefreshStatus();
        }
        private void CopyInvite(object sender,EventArgs e)
        {
            string invite=tunnel==null ? "" : tunnel.Invite;
            if (invite.Length==0) return;
            try { Clipboard.SetText(invite); notice="Invite copied. Send it privately to your squad."; }
            catch (Exception) { notice="Clipboard unavailable. Enter the invite shown above."; }
            noticeUntil=Wire.Now+3; RefreshStatus();
        }
        internal void RefreshStatus()
        {
            bool ok=relay!=null && relay.Running;
            if (tunnel!=null && tunnel.Failure.Length>0) { internetError=tunnel.Failure; CloseInternet(); }
            bool online=tunnel!=null && tunnel.Online;
            internet.Enabled=ok;
            internet.Text=tunnel==null ? "Start Internet playtest" : online ? "Close Internet" : "Cancel";
            internet.Bounds=online ? new Rectangle(S(664),S(476),S(148),S(40)) : new Rectangle(S(586),S(476),S(226),S(40));
            internet.AccessibleName=internet.Text;
            internet.Mode=tunnel==null ? ActionButton.Appearance.Gold : ActionButton.Appearance.Stop;
            internet.Invalidate();
            copyInvite.Visible=online;
            copyInvite.Text=Wire.Now<noticeUntil && notice.StartsWith("Invite copied",StringComparison.Ordinal)
                ? "Invite copied" : "Copy invite";
            cycle.Visible=addresses!=null && addresses.Length>1;
            configure.Enabled=true;copy.Enabled=ok;
            copy.Text=Wire.Now<noticeUntil && notice.StartsWith("Address copied",StringComparison.Ordinal)
                ? "Address copied" : "Copy LAN address";
            toggle.Text=ok ? "Stop server" : "Start server";
            toggle.Mode=ok ? ActionButton.Appearance.Stop : ActionButton.Appearance.Gold;
            toggle.AccessibleName=toggle.Text;toggle.Invalidate();
            var now=Wire.Now;
            if (ok && now-lastMeasure>.35)
            {
                var s=relay.Status();var total=s.Received+s.Sent;
                throughput=Math.Max(0,total-lastBytes)/1024d/(now-lastMeasure);
                lastMeasure=now;lastBytes=total;
                Array.Copy(graph,1,graph,0,graph.Length-1);
                graph[graph.Length-1]=(float)throughput;
            }
            Invalidate();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g=e.Graphics;
            g.ScaleTransform(scale,scale);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.TextRenderingHint=TextRenderingHint.ClearTypeGridFit;
            var s=relay==null ? new RoomStatus() : relay.Status();
            Style.Fill(g,Style.Base,0,0,DesignWidth,DesignHeight);
            Style.Contours(g,300,0,355,98);
            Style.Fill(g,Style.Gold,0,0,DesignWidth,3);
            Style.Badge(g,59,51,59,Style.Gold);
            Style.TextAt(g,"HOLLOW ACRE",99,18,260,41,31,Style.Text,true,"Bahnschrift");
            Style.Small(g,"PC SERVER   /   V1.3.0",101,57,250,Style.Muted);
            Color status=s.Online ? Style.Green : Style.Danger;
            Style.Dot(g,Color.FromArgb(44,status),710,40,7);
            Style.Dot(g,status,710,40,3.4f);
            Style.TextAt(g,s.Online ? "HOST ONLINE" : "HOST OFFLINE",719,26,113,27,14,status,true,"Bahnschrift",StringAlignment.Far);
            var time=TimeSpan.FromSeconds(s.Uptime);
            Style.Small(g,s.Online ? String.Format(CultureInfo.InvariantCulture,"{0:00}:{1:00}:{2:00}",(int)time.TotalHours,time.Minutes,time.Seconds)
                : "STANDBY",711,52,122,Style.Muted,true);
            Style.LineAt(g,Style.Line,28,98,832,98);

            PanelBox(g,28,116,353,316);
            Style.Small(g,"LAN ADDRESS",47,132,229,Style.Gold);
            string address=(addresses!=null ? addresses[selected] : "127.0.0.1")+":"+settings.Port;
            Style.TextAt(g,address,45,161,321,38,address.Length>19 ? 23 : 26,Style.Text,true,"Consolas");
            Style.TextAt(g,"Find this room on the LAN or enter its address.",46,261,320,22,13.5f,Style.Muted);
            Style.LineAt(g,Style.Line,48,299,361,299);
            Detail(g,311,"LAN code",settings.Code.Length==0 ? "Open" : settings.Code,settings.Code.Length>0?Style.Gold:Style.Text);
            Detail(g,349,"Access",settings.Remote ? "Routed" : settings.Loopback ? "This PC" : "Local / VPN",Style.Text);
            Detail(g,386,"Discovery",!s.Online ? "Offline" : s.Discovery ? "Automatic" : "Manual IP",s.Online && s.Discovery ? Style.Green : Style.Muted);

            PanelBox(g,397,116,435,316);
            Style.Small(g,"SQUAD",415,132,180,Style.Gold);
            Style.TextAt(g,s.Count+" / 4",695,127,117,30,18,Style.Text,true,"Consolas",StringAlignment.Far);
            for(int i=0;i<Wire.Slots;i++)
            {
                float y=169+i*57;
                Style.LineAt(g,Style.Line,417,y-5,812,y-5);
                var member=s.Members[i];
                Style.Fill(g,member==null ? Style.Field : Style.Hex(0x2B3A34),418,y+3,40,35);
                Style.TextAt(g,"0"+(i+1),418,y+2,40,36,16,member==null ? Style.Dim : Style.Green,true,"Consolas",StringAlignment.Center);
                if (member==null)
                {
                    Style.TextAt(g,"Open slot",469,y+5,220,30,15,Style.Dim);
                    Style.LineAt(g,Style.Line,794,y+20,811,y+20,2);
                }
                else
                {
                    Style.TextAt(g,member.Name,469,y-1,213,25,16,Style.Text,true);
                    string role=member.Leader ? "Squad lead" : "Operator";
                    Style.TextAt(g,role,469,y+21,215,20,12.5f,member.Leader ? Style.Gold : Style.Dim);
                    bool stale=member.HasPose && member.PoseAge>2;
                    string state=stale ? "IDLE" : member.Ready ? "READY" : "JOINED";
                    Style.Small(g,state,682,y+10,130,stale ? Style.Danger : member.Ready ? Style.Green : Style.Muted,true);
                }
            }
            Style.LineAt(g,Style.Line,417,392,812,392);
            Style.TextAt(g,s.Count==0 ? "Waiting for the first operator" : s.Ready+" of "+s.Count+" ready",414,395,256,29,13.5f,Style.Muted);
            Style.Small(g,s.HasWorld ? "SYNC ACTIVE" : "STANDBY",673,399,139,s.HasWorld ? Style.Green : Style.Dim,true);
            DrawInternet(g,s.Online);
            Style.Small(g,"TRAFFIC",29,571,190,Style.Dim);
            string rate=(s.Online ? throughput : 0).ToString(throughput<100 ? "0.0" : "0",CultureInfo.InvariantCulture)+" KiB/s";
            Style.TextAt(g,rate,27,591,142,31,18,Style.Text,true,"Consolas");
            DrawGraph(g,183,572,289,44,s.Online);
            Style.LineAt(g,Style.Line,28,639,832,639);
            string info=Wire.Now<noticeUntil ? notice : error.Length>0 ? error : log.Last;
            if (s.Online && selected==0 && addresses!=null && addresses[0]=="127.0.0.1" && !settings.Loopback)
                info="No LAN adapter found. Connect to Wi-Fi or Ethernet and restart this room.";
            Style.TextAt(g,info,26,651,762,25,13.5f,error.Length>0 ? Style.Danger : Style.Muted);
            for(int i=0;i<4;i++) Style.LineAt(g,Style.Gold,803+i*7,670,810+i*7,658,2);
        }
        private void DrawInternet(Graphics g,bool hosting)
        {
            PanelBox(g,28,448,804,96);
            string invite=tunnel==null ? "" : tunnel.Invite;
            bool online=invite.Length!=0, busy=tunnel!=null && !online;
            string status=online ? "ONLINE" : busy ? "CONNECTING" : "OFF";
            Style.Small(g,"INTERNET PLAYTEST   /   "+status,47,457,455,online ? Style.Green : Style.Gold);
            if (online)
            {
                if (invite.Length<=48)
                {
                    float size=Math.Min(20f,715f/invite.Length);
                    Style.TextAt(g,invite,45,478,447,29,size,Style.Text,true,"Consolas");
                }
                else
                {
                    int split=invite.LastIndexOf('-',Math.Min(40,invite.Length-1))+1;
                    if (split<invite.Length-41) split=invite.Length/2;
                    Style.TextAt(g,invite.Substring(0,split),45,476,447,20,17,Style.Text,true,"Consolas");
                    Style.TextAt(g,invite.Substring(split),45,495,447,20,17,Style.Text,true,"Consolas");
                }
                Style.TextAt(g,"Share privately. The invite expires when you close Internet play.",46,515,452,22,13.5f,Style.Muted);
            }
            else
            {
                Style.TextAt(g,!hosting ? "Start the server to invite friends" : busy ? "Connecting to Cloudflare..." :
                    "Play with friends on other networks",46,479,510,28,18,Style.Text,true);
                string detail=internetError.Length>0 ? internetError : busy ? "The private invite will appear here when the connection is ready." :
                    "Creates a temporary Cloudflare link. Anyone with the full invite can join.";
                Style.TextAt(g,detail,46,511,526,22,13.5f,internetError.Length>0 ? Style.Danger : Style.Muted);
            }
        }
        private static void Detail(Graphics g,float y,string label,string value,Color color)
        {
            Style.TextAt(g,label,46,y,135,26,14.5f,Style.Muted);
            Style.TextAt(g,value,172,y,191,26,15,color,true,"Segoe UI",StringAlignment.Far);
        }
        private static void PanelBox(Graphics g,int x,int y,int w,int h)
        {
            Style.Fill(g,Style.Line,x,y,w,h);Style.Fill(g,Style.Panel,x+1,y+1,w-2,h-2);
            Style.LineAt(g,Style.Gold,x,y,x+17,y,2);
        }
        private void DrawGraph(Graphics g,float x,float y,float w,float h,bool online)
        {
            Style.Fill(g,Style.Field,x,y,w,h);
            for(int i=1;i<8;++i)Style.LineAt(g,Style.Panel,x+i*w/8,y,x+i*w/8,y+h);
            for(int j=1;j<4;++j)Style.LineAt(g,Style.Panel,x,y+j*h/4,x+w,y+j*h/4);
            float max=4;
            foreach(float n in graph) max=Math.Max(n,max);
            if (!online) return;
            for(int i=0;i<graph.Length;i++)
            {
                float bar=1+(h-5)*graph[i]/max;
                Style.Fill(g,graph[i]<.01f ? Style.Line : Style.Green,x+i*w/graph.Length,y+h-bar-2,3,bar);
            }
        }
    }
}
