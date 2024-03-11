using QRCoder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static IV.ZKAnpr.AlprSDK;

namespace TGMS.TollCollector.OnScreenKeyboards {
    public partial class FreeVehicleListForm : Form {
        public string paymentMode { get; private set; }
        public string qrString { get; private set; }
        public string _qrCode;
        public FreeVehicleListForm() {
            InitializeComponent();
            //if (qrCode != null) {
            //    textBox1 = new TextBox();
            //    _qrCode = qrCode;
            //    textBox1.Text = qrCode; 
            //}
        }

    }
}
