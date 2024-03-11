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
using TGMS.TollCollector.Utils;
using static IV.ZKAnpr.AlprSDK;

namespace TGMS.TollCollector.OnScreenKeyboards {
    public partial class VehicleClassForm : Form {
        public string paymentMode { get; private set; }
        public string carClass { get; private set; }
        public string _qrCode;
        public VehicleClassForm() {
            InitializeComponent();

            //if (qrCode != null) {
            //    textBox1 = new TextBox();
            //    _qrCode = qrCode;
            //    textBox1.Text = qrCode; 
            //}
        }


        //protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
        //    if (keyData == Keys.Enter) {
        //        qrString = textBox1.Text;
        //        textBox1.SelectAll();
        //    }
        //    return base.ProcessCmdKey(ref msg, keyData);
        //}

        private void PaymentForm_Load(object sender, EventArgs e) {

        }

        private void Buttons_Click(object sender, EventArgs e) {
            Sound.Beep();

            if (sender is Button button) {
                carClass = button.Text;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
