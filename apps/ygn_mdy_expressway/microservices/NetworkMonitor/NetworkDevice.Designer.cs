namespace NetworkMonitor {
    partial class NetworkDevice {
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            labelName = new Label();
            pictureBoxThumbnail = new PictureBox();
            labelIP = new Label();
            labelCheckTime = new Label();
            labelStatusTime = new Label();
            circularLabel1 = new CircularLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBoxThumbnail).BeginInit();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.Location = new Point(57, 3);
            labelName.Name = "labelName";
            labelName.Size = new Size(110, 23);
            labelName.TabIndex = 0;
            labelName.Text = "Device1";
            labelName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pictureBoxThumbnail
            // 
            pictureBoxThumbnail.Location = new Point(3, 3);
            pictureBoxThumbnail.Name = "pictureBoxThumbnail";
            pictureBoxThumbnail.Size = new Size(48, 48);
            pictureBoxThumbnail.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxThumbnail.TabIndex = 1;
            pictureBoxThumbnail.TabStop = false;
            // 
            // labelIP
            // 
            labelIP.Location = new Point(57, 26);
            labelIP.Name = "labelIP";
            labelIP.Size = new Size(110, 23);
            labelIP.TabIndex = 2;
            labelIP.Text = "192.168.1.1";
            labelIP.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelCheckTime
            // 
            labelCheckTime.AutoSize = true;
            labelCheckTime.Location = new Point(173, 30);
            labelCheckTime.Name = "labelCheckTime";
            labelCheckTime.Size = new Size(34, 15);
            labelCheckTime.TabIndex = 4;
            labelCheckTime.Text = "00:00";
            // 
            // labelStatusTime
            // 
            labelStatusTime.AutoSize = true;
            labelStatusTime.Location = new Point(173, 7);
            labelStatusTime.Name = "labelStatusTime";
            labelStatusTime.Size = new Size(49, 15);
            labelStatusTime.TabIndex = 5;
            labelStatusTime.Text = "00:00:00";
            // 
            // circularLabel1
            // 
            circularLabel1.BackColor = Color.Red;
            circularLabel1.Location = new Point(239, 14);
            circularLabel1.Name = "circularLabel1";
            circularLabel1.Size = new Size(24, 24);
            circularLabel1.TabIndex = 6;
            // 
            // NetworkDevice
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(circularLabel1);
            Controls.Add(labelStatusTime);
            Controls.Add(labelCheckTime);
            Controls.Add(labelIP);
            Controls.Add(pictureBoxThumbnail);
            Controls.Add(labelName);
            Name = "NetworkDevice";
            Size = new Size(276, 55);
            ((System.ComponentModel.ISupportInitialize)pictureBoxThumbnail).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelName;
        private PictureBox pictureBoxThumbnail;
        private Label labelIP;
        private Label labelCheckTime;
        private Label labelStatusTime;
        private CircularLabel circularLabel1;
    }
}
