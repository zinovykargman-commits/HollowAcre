using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace HollowAcre.Server
{
    internal static class IconBuilder
    {
        internal static int Main(string[] args)
        {
            var sizes=new[]{16,24,32,48,64,128,256};
            var images=new byte[sizes.Length][];
            for (int i=0;i<sizes.Length;i++)
            {
                int size=sizes[i];
                using (var bitmap=new Bitmap(size,size,PixelFormat.Format32bppArgb))
                using (var g=Graphics.FromImage(bitmap))
                using (var stream=new MemoryStream())
                {
                    g.SmoothingMode=SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);
                    Style.Dot(g,Style.Base,size*.5f,size*.5f,size*.495f);
                    Style.Badge(g,size*.5f,size*.5f,size*.91f,Style.Gold);
                    bitmap.Save(stream,ImageFormat.Png);
                    images[i]=stream.ToArray();
                }
            }
            using (var writer=new BinaryWriter(File.Create(args[0])))
            {
                writer.Write((ushort)0);writer.Write((ushort)1);writer.Write((ushort)sizes.Length);
                int offset=6+16*sizes.Length;
                for(int i=0;i<sizes.Length;i++)
                {
                    writer.Write((byte)(sizes[i]%256));writer.Write((byte)(sizes[i]%256));
                    writer.Write((ushort)0);writer.Write((ushort)1);writer.Write((ushort)32);
                    writer.Write(images[i].Length);writer.Write(offset);offset+=images[i].Length;
                }
                foreach(var image in images) writer.Write(image);
            }
            return 0;
        }
    }
}
