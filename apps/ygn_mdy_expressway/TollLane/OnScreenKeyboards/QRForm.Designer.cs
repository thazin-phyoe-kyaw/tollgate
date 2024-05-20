namespace TollLane.OnScreenKeyboards {
    partial class QRForm {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            qrTextBox = new TextBox();
            SuspendLayout();
            // 
            // qrTextBox
            // 
            qrTextBox.Location = new Point(31, 35);
            qrTextBox.Multiline = true;
            qrTextBox.Name = "qrTextBox";
            qrTextBox.Size = new Size(486, 75);
            qrTextBox.TabIndex = 0;
            qrTextBox.KeyPress += qrTextBox_KeyPress;
            // 
            // QRForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(545, 142);
            Controls.Add(qrTextBox);
            Name = "QRForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QRForm";
            Load += QRForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox qrTextBox;
    }
}