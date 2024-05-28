using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.Utils {
    public static class ImageHelper {
        public static byte[] CropImage(byte[] originalImageBytes, Rectangle cropArea) {
            using (var originalStream = new MemoryStream(originalImageBytes))
            using (var originalImage = Image.FromStream(originalStream)) {
                using (var croppedImage = new Bitmap(cropArea.Width, cropArea.Height)) {
                    using (var graphics = Graphics.FromImage(croppedImage)) {
                        graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                        graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                        graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                        graphics.DrawImage(originalImage, new Rectangle(0, 0, cropArea.Width, cropArea.Height), cropArea, GraphicsUnit.Pixel);
                    }

                    using (var croppedStream = new MemoryStream()) {
                        croppedImage.Save(croppedStream, ImageFormat.Jpeg);
                        return croppedStream.ToArray();
                    }
                }
            }
        }
    }
}
