namespace LoadCellDemo {
    partial class MainForm {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            buttonConnect = new Button();
            comboBoxComPorts = new ComboBox();
            labelWeight = new Label();
            SuspendLayout();
            // 
            // buttonConnect
            // 
            buttonConnect.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonConnect.Location = new Point(24, 93);
            buttonConnect.Margin = new Padding(3, 4, 3, 4);
            buttonConnect.Name = "buttonConnect";
            buttonConnect.Size = new Size(138, 67);
            buttonConnect.TabIndex = 0;
            buttonConnect.Tag = "0";
            buttonConnect.Text = "Connect";
            buttonConnect.UseVisualStyleBackColor = true;
            buttonConnect.Click += buttonConnect_Click;
            // 
            // comboBoxComPorts
            // 
            comboBoxComPorts.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxComPorts.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxComPorts.FormattingEnabled = true;
            comboBoxComPorts.Location = new Point(24, 35);
            comboBoxComPorts.Margin = new Padding(3, 4, 3, 4);
            comboBoxComPorts.Name = "comboBoxComPorts";
            comboBoxComPorts.Size = new Size(138, 36);
            comboBoxComPorts.TabIndex = 1;
            // 
            // labelWeight
            // 
            labelWeight.BorderStyle = BorderStyle.FixedSingle;
            labelWeight.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelWeight.Location = new Point(197, 35);
            labelWeight.Name = "labelWeight";
            labelWeight.Size = new Size(209, 125);
            labelWeight.TabIndex = 2;
            labelWeight.Text = "Weight";
            labelWeight.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(433, 188);
            Controls.Add(labelWeight);
            Controls.Add(comboBoxComPorts);
            Controls.Add(buttonConnect);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "MainForm";
            Text = "LoadCell Testing";
            FormClosing += MainForm_FormClosing;
            ResumeLayout(false);
        }

        #endregion

        private Button buttonConnect;
        private ComboBox comboBoxComPorts;
        private Label labelWeight;
    }
}
