using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TollLane.OnScreenKeyboards {
    public partial class QRForm : Form {
        public string qrCode { get; private set; }
        public QRForm() {
            InitializeComponent();
        }

        private void QRForm_Load(object sender, EventArgs e) {
            //qrTextBox.Focus();
        }


        private void qrTextBox_KeyPress(object sender, KeyPressEventArgs e) {
            // Check if the Enter key was pressed
            if (e.KeyChar == (char)Keys.Enter) {
                e.Handled = true; // Prevent the 'ding' sound
                qrCode = qrTextBox.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
