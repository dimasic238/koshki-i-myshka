using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace CatsAndRat
{
    class IconMaker
    {
        static void Main(string[] args)
        {
            int[] sizes = {16,24,32,48,64,128,256};
            using (var output=new BinaryWriter(File.Create(args[0])))
            using (var sticker=Art.Sticker(0,512))
            {
                output.Write((ushort)0); output.Write((ushort)1); output.Write((ushort)sizes.Length);
                int offset=6+16*sizes.Length;
                foreach (int size in sizes)
                {
                    using(var image=new Bitmap(sticker,size,size))
                    using(var stream=new MemoryStream())
                    {
                        image.Save(stream,ImageFormat.Png);
                        output.Write((byte)size); output.Write((byte)size); output.Write((ushort)0);
                        output.Write((ushort)1); output.Write((ushort)32);
                        output.Write((int)stream.Length); output.Write(offset);
                        long pos=output.BaseStream.Position;
                        output.BaseStream.Position=offset;
                        output.Write(stream.ToArray());
                        offset+=(int)stream.Length;
                        output.BaseStream.Position=pos;
                    }
                }
            }
        }
    }
}
