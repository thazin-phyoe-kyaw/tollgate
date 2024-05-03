using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.ZKAnpr {
    public delegate void LPRCCaptureJpgEventHandler(object sender, LPRCCaptureJpgEventArgs e);
    public class LPRCCaptureJpgEventArgs : EventArgs {
        public Image Image { get; private set; }
        public string LicensePlate { get; private set; }

        public LPRCCaptureJpgEventArgs(byte[] jpegByteArray, string licensePlate) {
            Image = (Bitmap)new ImageConverter().ConvertFrom(jpegByteArray);
            LicensePlate = licensePlate;
        }

    }
}
