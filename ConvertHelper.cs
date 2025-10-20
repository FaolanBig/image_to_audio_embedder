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
        private Image img;
        public Image Img { get { return img; } }
        public void loadImage(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    ToLog.Inf("loading image");
                    img = Image.FromFile(path);
                    ToLog.Suc("loaded image");
                }
            }
            catch (Exception ex)
            {
                ToLog.Err(ex);
                Environment.Exit(1);
            }
        }
        private Bitmap bmp;
        public Bitmap Bitmap { get { return bmp; } }
        public void LoadBitmap(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    ToLog.Inf("loading bitmap");
                    bmp = new Bitmap(path);
                    ToLog.Suc("loaded image");
                }
            }
            catch (Exception ex)
            {
                ToLog.Err(ex);
                Environment.Exit(1);
            }
        }
        public void ConvertToBitmap()
        {
            try
            {
                ToLog.Inf("converting image to bitmap");
                bmp = new Bitmap(img.Width, img.Height); //maybe use this: new Bitmap(pngImage.Width, pngImage.Height, PixelFormat.Format32bppArgb)
                using (var graphics = Graphics.FromImage(bmp))
                {
                    graphics.DrawImage(img, 0, 0, img.Width, img.Height);
                }
                ToLog.Suc("converted image to bitmap");
            }
            catch (Exception ex)
            {
                ToLog.Err(ex);
                Environment.Exit(1);
            }
        }
        public byte[] BitmapToByteArray()
        {
            ImageConverter imgConverter = new ImageConverter();
            return (byte[])imgConverter.ConvertTo(img, typeof(byte[]));
        }
    }
}
