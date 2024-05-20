namespace TollLaneBootstrapper {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            pictureBoxLoading = new PictureBox();
            labelName = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLoading).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxLoading
            // 
            pictureBoxLoading.Image = (Image)resources.GetObject("pictureBoxLoading.Image");
            pictureBoxLoading.Location = new Point(54, 69);
            pictureBoxLoading.Margin = new Padding(3, 4, 3, 4);
            pictureBoxLoading.Name = "pictureBoxLoading";
            pictureBoxLoading.Size = new Size(329, 167);
            pictureBoxLoading.TabIndex = 0;
            pictureBoxLoading.TabStop = false;
            pictureBoxLoading.MouseDown += pictureBoxLoading_MouseDown;
            // 
            // labelName
            // 
            labelName.Font = new Font("Segoe UI", 14.8F, FontStyle.Bold);
            labelName.ForeColor = Color.FromArgb(51, 101, 170);
            labelName.Location = new Point(0, -1);
            labelName.Name = "labelName";
            labelName.Size = new Size(393, 54);
            labelName.TabIndex = 1;
            labelName.Text = "Tollgate Management System";
            labelName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(392, 212);
            ControlBox = false;
            Controls.Add(labelName);
            Controls.Add(pictureBoxLoading);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TollLane";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBoxLoading).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxLoading;
        private Label labelName;
    }
}
