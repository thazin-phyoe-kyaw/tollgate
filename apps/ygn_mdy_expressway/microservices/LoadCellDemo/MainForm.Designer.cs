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
            buttonConnect.Location = new Point(21, 70);
            buttonConnect.Name = "buttonConnect";
            buttonConnect.Size = new Size(121, 50);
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
            comboBoxComPorts.Location = new Point(21, 26);
            comboBoxComPorts.Name = "comboBoxComPorts";
            comboBoxComPorts.Size = new Size(121, 29);
            comboBoxComPorts.TabIndex = 1;
            // 
            // labelWeight
            // 
            labelWeight.BorderStyle = BorderStyle.FixedSingle;
            labelWeight.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelWeight.Location = new Point(172, 26);
            labelWeight.Name = "labelWeight";
            labelWeight.Size = new Size(183, 94);
            labelWeight.TabIndex = 2;
            labelWeight.Text = "label1";
            labelWeight.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(379, 141);
            Controls.Add(labelWeight);
            Controls.Add(comboBoxComPorts);
            Controls.Add(buttonConnect);
            FormBorderStyle = FormBorderStyle.FixedSingle;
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
