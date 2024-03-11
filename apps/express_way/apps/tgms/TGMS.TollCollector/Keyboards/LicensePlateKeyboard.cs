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

namespace TGMS.TollCollector.Keyboards {
    public partial class LicensePlateKeyboard : Form {
        public string LicensePlate { get; private set; }

        public LicensePlateKeyboard() {
            InitializeComponent();
        }

        private void NumberPlateKeyboard_Load(object sender, EventArgs e) {
        }

        private void EnableRLGButton(bool enable = true) {
            buttonRLG.Enabled = enable;
        }

        private void ButtonRLG_Click(object sender, EventArgs e) {
            Sound.Beep();
            textBoxNumberPlate.Text += "RLG";
        }

        private void ButtonTMP_Click(object sender, EventArgs e) {
            Sound.Beep();
            textBoxNumberPlate.Text += "TMP";
        }

        private void ButtonHSE_Click(object sender, EventArgs e) {
            Sound.Beep();
            textBoxNumberPlate.Text += "HSE";
        }

        private void Buttons_Click(object sender, EventArgs e) {
            Sound.Beep();

            if (sender is Button button) {
                if (textBoxNumberPlate.Text.Length < 9) {
                    textBoxNumberPlate.Text += button.Text;
                }
            }
        }

        private void ButtonOK_Click(object sender, EventArgs e) {
            Sound.Beep();

            LicensePlate = textBoxNumberPlate.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
            if (keyData == Keys.Enter) {
                LicensePlate = textBoxNumberPlate.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ButtonClear_Click(object sender, EventArgs e) {
            Sound.Beep();

            textBoxNumberPlate.Text = string.Empty;
        }
    }
}
