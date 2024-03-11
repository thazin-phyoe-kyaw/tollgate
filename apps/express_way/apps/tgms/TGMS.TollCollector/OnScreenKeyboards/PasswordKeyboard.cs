using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TGMS.TollCollector.OnScreenKeyboards {
    public partial class PasswordKeyboard : Form {
        public string Password { get; private set; }
        public PasswordKeyboard() {
            InitializeComponent();
        }

        private void button0to9_Click(object sender, EventArgs e) {
            if (sender is Button button) {
                textBoxPassword.Text += button.Tag as string;
            }
        }

        private void buttonOk_Click(object sender, EventArgs e) {
            Password = textBoxPassword.Text;
        }

        private void buttonDel_Click(object sender, EventArgs e) {
            textBoxPassword.Text = string.Empty;
        }

        private void PasswordKeyboard_Load(object sender, EventArgs e) {

        }
    }
}
