namespace SerialDemo {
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
            buttonChannel1 = new Button();
            buttonChannel2 = new Button();
            buttonReadStatus = new Button();
            comboBoxComPorts = new ComboBox();
            labelError = new Label();
            SuspendLayout();
            // 
            // buttonChannel1
            // 
            buttonChannel1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonChannel1.Location = new Point(28, 155);
            buttonChannel1.Name = "buttonChannel1";
            buttonChannel1.Size = new Size(190, 105);
            buttonChannel1.TabIndex = 0;
            buttonChannel1.Text = "Channel 1";
            buttonChannel1.UseVisualStyleBackColor = true;
            buttonChannel1.Click += buttonChannel1_Click;
            // 
            // buttonChannel2
            // 
            buttonChannel2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonChannel2.Location = new Point(245, 155);
            buttonChannel2.Name = "buttonChannel2";
            buttonChannel2.Size = new Size(190, 105);
            buttonChannel2.TabIndex = 1;
            buttonChannel2.Text = "Channel 2";
            buttonChannel2.UseVisualStyleBackColor = true;
            buttonChannel2.Click += buttonChannel2_Click;
            // 
            // buttonReadStatus
            // 
            buttonReadStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonReadStatus.Location = new Point(28, 76);
            buttonReadStatus.Name = "buttonReadStatus";
            buttonReadStatus.Size = new Size(190, 50);
            buttonReadStatus.TabIndex = 2;
            buttonReadStatus.Text = "Read Status";
            buttonReadStatus.UseVisualStyleBackColor = true;
            buttonReadStatus.Click += buttonReadStatus_Click;
            // 
            // comboBoxComPorts
            // 
            comboBoxComPorts.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxComPorts.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxComPorts.FormattingEnabled = true;
            comboBoxComPorts.Location = new Point(28, 22);
            comboBoxComPorts.Name = "comboBoxComPorts";
            comboBoxComPorts.Size = new Size(407, 29);
            comboBoxComPorts.TabIndex = 3;
            comboBoxComPorts.SelectedIndexChanged += comboBoxComPorts_SelectedIndexChanged;
            // 
            // labelError
            // 
            labelError.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelError.ForeColor = Color.Red;
            labelError.Location = new Point(28, 287);
            labelError.Name = "labelError";
            labelError.Size = new Size(407, 23);
            labelError.TabIndex = 4;
            labelError.Text = "...";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(461, 331);
            Controls.Add(labelError);
            Controls.Add(comboBoxComPorts);
            Controls.Add(buttonReadStatus);
            Controls.Add(buttonChannel2);
            Controls.Add(buttonChannel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            Text = "Serial Demo";
            Load += MainForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button buttonChannel1;
        private Button buttonChannel2;
        private Button buttonReadStatus;
        private ComboBox comboBoxComPorts;
        private Label labelError;
    }
}
