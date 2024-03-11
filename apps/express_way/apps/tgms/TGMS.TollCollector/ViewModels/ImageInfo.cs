using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.ViewModels
{
    public class ImageInfo
    {
        public Image Image { get; }
        public FileInfo FileInfo { get; }

        public ImageInfo(Image image, FileInfo fileInfo) {
            Image = image;
            FileInfo = fileInfo;
        }
    }
}
