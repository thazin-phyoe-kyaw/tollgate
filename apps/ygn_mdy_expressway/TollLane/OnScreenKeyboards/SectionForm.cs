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
    public partial class SectionForm : Form {
        public string labelSc { get; private set; }
        public SectionForm() {
            InitializeComponent();
        }

        private void Button_Click(object sender, EventArgs e) {
            if (sender is Button button) {
                labelSc = button.Tag as string;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
