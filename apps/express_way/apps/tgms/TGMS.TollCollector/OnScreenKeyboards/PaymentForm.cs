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

namespace PMS.Terminal.OnScreenKeyboards {
    public partial class PaymentForm : Form {
        public string paymentMode { get; private set; }
        public string qrString { get; private set; }
        public string _qrCode;
        public PaymentForm() {
            InitializeComponent();
            textBox1.SelectAll();
            //if (qrCode != null) {
            //    textBox1 = new TextBox();
            //    _qrCode = qrCode;
            //    textBox1.Text = qrCode; 
            //}
        }


        private void button1_Click(object sender, EventArgs e) {
            this.DialogResult = DialogResult.OK;
            this.Close();

        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
            if (keyData == Keys.Enter) {
                qrString = textBox1.Text;
                textBox1.SelectAll();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void PaymentForm_Load(object sender, EventArgs e) {
            //textBox1.Text = string.Empty;
            //this.ActiveControl = textBox1;
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e) {
            qrString = textBox1.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
           
        }
    }
}
