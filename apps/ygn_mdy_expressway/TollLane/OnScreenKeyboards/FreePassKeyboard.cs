using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TollLane.TollLane.DataContext;
using static System.Windows.Forms.DataFormats;

namespace TollLane.TollLane.OnScreenKeyboards {
    public partial class FreePassKeyboard : Form {
        //private LedController _ledController;
        //private LedController _ledController;
        public string freepass { get; private set; }
        private Panel panel1;



        public FreePassKeyboard(List<FreePassType> freepassType) {
            InitializeComponent();
            loadFreePass(freepassType);
      
        }

        private void InitializeComponent() {
            panel1 = new Panel();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightSteelBlue;
            panel1.Location = new Point(16, 18);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 169);
            panel1.TabIndex = 0;
            // 
            // FreePassKeyboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(827, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(panel1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "FreePassKeyboard";
            Text = "FreePassKeyboard";
            Load += PasswordKeyboard_Load;
            ResumeLayout(false);
        }

        private void PasswordKeyboard_Load(object sender, EventArgs e) {
         
        }

        private void loadFreePass(List<FreePassType> freepasses) {
            if (freepasses != null) {
                var count = freepasses.Count;
                Button[] buttons = new Button[count];
                int buttonWidth = 130;
                int buttonHeight = 100;
                int spacing = 20;
                int panelPadding = 20;

                for (int i = 0; i < count; i++) {
                    buttons[i] = new Button {
                        Text = $"{freepasses[i].name}",
                        Tag = freepasses[i],
                        Size = new Size(buttonWidth, buttonHeight),
                        Location = new Point(panelPadding + (i * (buttonWidth + spacing)), panelPadding),
                        Font = new Font("Arial", 16, FontStyle.Bold),
                        BackColor = Color.White,
                        ForeColor = Color.DarkBlue
                    };
                    buttons[i].Click += new EventHandler(Button_Click);
                    panel1.Controls.Add(buttons[i]);
                }

                // Calculate the required width of the panel
                int requiredWidth = panelPadding + (count * (buttonWidth + spacing));
                // Ensure the form size is sufficient to hold the panel and its buttons
                this.ClientSize = new Size(requiredWidth + 2 * panelPadding, buttonHeight +4 * panelPadding);

                // Adjust the size of the panel
                panel1.Size = new Size(requiredWidth, buttonHeight + 2 * panelPadding);
            }
        }

        protected void Button_Click(object sender, EventArgs e) {
            Button clickedButton = sender as Button;
            if (clickedButton != null) {
                freepass = clickedButton.Text;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
        }
}
