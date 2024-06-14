using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NetworkMonitor {
    public partial class CircularLabel : Label {
        public CircularLabel() {
            InitializeComponent();
            this.BackColor = Color.Red;
            this.AutoSize = false;
            this.Text = "";
            this.Width = 32;
            this.Height = 32;
        }

        protected override void OnPaint(PaintEventArgs pe) {
            Graphics g = pe.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (SolidBrush brush = new SolidBrush(this.BackColor)) {
                g.FillEllipse(brush, 0, 0, this.Width, this.Height);
            }

            using (StringFormat sf = new StringFormat()) {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                g.DrawString(this.Text, this.Font, Brushes.White, this.ClientRectangle, sf);
            }
        }

        protected override void OnResize(EventArgs e) {
            base.OnResize(e);
            this.Width = this.Height; // Make it circular by keeping width and height the same

            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, this.Width, this.Height);
            this.Region = new Region(path);
        }
    }
}
