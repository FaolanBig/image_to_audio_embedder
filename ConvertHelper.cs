using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Drawing;

namespace image_to_audio_embedder
{
    internal class ConvertHelper
    {
        internal static byte[] StringToByteArray(string str)
        {
            return Encoding.UTF8.GetBytes(str);
        }
        internal static string ByteArrayToString(byte[] bytes)
        {
            return Encoding.UTF8.GetString(bytes);
        }
        internal Image img;
        internal void loadImage(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    img = Image.FromFile(path);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
        internal byte[] BitmapToByteArray()
        {
            ImageConverter imgConverter = new ImageConverter();
            return (byte[])imgConverter.ConvertTo(img, typeof(byte[]));
        }
    }
}
