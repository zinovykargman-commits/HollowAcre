using System;
using System.Drawing;
using System.Windows.Forms;

namespace HollowAcre.Server
{
    internal sealed class ConfigureRoom : Form
    {
        internal Settings Result;
        private readonly TextBox port, code;
        private readonly CheckBox remote;
        private readonly Label message;

        internal ConfigureRoom(Settings current)
        {
            Text="Hollow Acre  /  Room settings";
            Result=current.Copy();
            AutoScaleDimensions=new SizeF(96,96);
            AutoScaleMode=AutoScaleMode.Dpi;
            FormBorderStyle=FormBorderStyle.FixedDialog; MaximizeBox=MinimizeBox=false;
            ShowInTaskbar=false;
            StartPosition=FormStartPosition.CenterParent;
            BackColor=Style.Base;ForeColor=Style.Text;
            ClientSize=new Size(466,397);
            AddLabel("ROOM SETTINGS",23,12,420,42,20,Style.Gold,true);
            AddLabel("Port",25,62,155,24,14,Style.Muted,false);
            AddLabel("LAN code  ·  optional",199,62,245,24,14,Style.Muted,false);
            port=AddField(current.Port.ToString(),25,91,151,5);
            code=AddField(current.Code,200,91,239,8);
            AddLabel("Use 4 to 8 digits. Leave it blank for open LAN play.",24,129,420,29,14,Style.Muted,false);
            remote=new CheckBox {
                Text="Allow routed TCP connections (advanced)",
                Checked=current.Remote, Enabled=!current.Loopback,
                ForeColor=Style.Text, BackColor=Style.Base, AutoSize=false,
                Bounds=new Rectangle(27,168,420,32),
                Font=new Font("Segoe UI",14,FontStyle.Bold,GraphicsUnit.Pixel)
            };
            Controls.Add(remote);
            AddLabel("Routed TCP is unencrypted and needs at least six digits. For friends on other networks, leave this off and use Start Internet playtest on the dashboard.",
                24,204,416,67,14,Style.Muted,false);
            message=AddLabel("Applying changes resets the mission and expires any Internet invite.",
                24,270,419,58,14,Style.Gold,false);
            var back=new ActionButton("Cancel",ActionButton.Appearance.Normal) {
                Bounds=new Rectangle(26,333,146,40),DialogResult=DialogResult.Cancel };
            Controls.Add(back);CancelButton=back;
            var apply=new ActionButton("Apply and host",ActionButton.Appearance.Gold) {
                Bounds=new Rectangle(190,333,250,40) };
            apply.Click+=Apply;
            Controls.Add(apply);AcceptButton=apply;
        }
        private TextBox AddField(string value,int x,int y,int w,int length)
        {
            var field=new TextBox {
                Text=value, BackColor=Style.Panel, ForeColor=Style.Text, BorderStyle=BorderStyle.FixedSingle,
                MaxLength=length, Bounds=new Rectangle(x,y,w,30), Font=new Font("Consolas",20,FontStyle.Bold,GraphicsUnit.Pixel)
            };
            field.KeyPress+=delegate(object sender,KeyPressEventArgs e) {
                if (!Char.IsControl(e.KeyChar) && (e.KeyChar<'0'||e.KeyChar>'9')) e.Handled=true;
            };
            Controls.Add(field);return field;
        }
        private Label AddLabel(string value,int x,int y,int w,int h,float size,Color tint,bool bold)
        {
            var label=new Label {
                Text=value, AutoSize=false, ForeColor=tint, Bounds=new Rectangle(x,y,w,h),
                TextAlign=ContentAlignment.MiddleLeft,
                Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel)
            };
            Controls.Add(label); return label;
        }
        private void Apply(object sender,EventArgs e)
        {
            int n;
            if (!Int32.TryParse(port.Text,out n)) n=0;
            Result.Port=n;Result.Code=code.Text.Trim();Result.Remote=remote.Checked;
            try { Result.Validate(); }
            catch (ArgumentException problem)
            {
                message.Text=problem.Message;message.ForeColor=Style.Danger;
                return;
            }
            DialogResult=DialogResult.OK;
            Close();
        }
    }
}
