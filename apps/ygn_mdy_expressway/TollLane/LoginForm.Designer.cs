namespace TollLane.TollLane {
    partial class LoginForm {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            textBoxPassword = new TextBox();
            iconButtonLogin = new FontAwesome.Sharp.IconButton();
            iconButtonExit = new FontAwesome.Sharp.IconButton();
            label3 = new Label();
            labelErrorMessage = new Label();
            iconPictureBoxKeyboard = new FontAwesome.Sharp.IconPictureBox();
            labelUserName = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)iconPictureBoxKeyboard).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(125, 278);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PasswordChar = '*';
            textBoxPassword.Size = new Size(180, 32);
            textBoxPassword.TabIndex = 4;
            // 
            // iconButtonLogin
            // 
            iconButtonLogin.DialogResult = DialogResult.OK;
            iconButtonLogin.Font = new Font("Segoe UI", 12F);
            iconButtonLogin.IconChar = FontAwesome.Sharp.IconChar.SignIn;
            iconButtonLogin.IconColor = Color.Black;
            iconButtonLogin.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButtonLogin.Location = new Point(40, 336);
            iconButtonLogin.Name = "iconButtonLogin";
            iconButtonLogin.Size = new Size(179, 57);
            iconButtonLogin.TabIndex = 5;
            iconButtonLogin.Text = "Login";
            iconButtonLogin.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButtonLogin.UseVisualStyleBackColor = true;
            iconButtonLogin.Click += iconButtonLogin_Click;
            // 
            // iconButtonExit
            // 
            iconButtonExit.DialogResult = DialogResult.Cancel;
            iconButtonExit.Font = new Font("Segoe UI", 12F);
            iconButtonExit.IconChar = FontAwesome.Sharp.IconChar.SignOut;
            iconButtonExit.IconColor = Color.Black;
            iconButtonExit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButtonExit.Location = new Point(230, 336);
            iconButtonExit.Name = "iconButtonExit";
            iconButtonExit.Size = new Size(174, 57);
            iconButtonExit.TabIndex = 6;
            iconButtonExit.Text = "Exit";
            iconButtonExit.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButtonExit.UseVisualStyleBackColor = true;
            iconButtonExit.Click += iconButtonExit_Click;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(12, 9);
            label3.Name = "label3";
            label3.Size = new Size(428, 43);
            label3.TabIndex = 7;
            label3.Text = "Toll Gate Management System";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelErrorMessage
            // 
            labelErrorMessage.AutoSize = true;
            labelErrorMessage.ForeColor = Color.Red;
            labelErrorMessage.Location = new Point(185, 402);
            labelErrorMessage.Name = "labelErrorMessage";
            labelErrorMessage.Size = new Size(53, 25);
            labelErrorMessage.TabIndex = 9;
            labelErrorMessage.Text = "label";
            labelErrorMessage.TextAlign = ContentAlignment.BottomCenter;
            // 
            // iconPictureBoxKeyboard
            // 
            iconPictureBoxKeyboard.BackColor = SystemColors.Control;
            iconPictureBoxKeyboard.ForeColor = SystemColors.ControlText;
            iconPictureBoxKeyboard.IconChar = FontAwesome.Sharp.IconChar.Keyboard;
            iconPictureBoxKeyboard.IconColor = SystemColors.ControlText;
            iconPictureBoxKeyboard.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBoxKeyboard.IconSize = 70;
            iconPictureBoxKeyboard.Location = new Point(308, 264);
            iconPictureBoxKeyboard.Margin = new Padding(2);
            iconPictureBoxKeyboard.Name = "iconPictureBoxKeyboard";
            iconPictureBoxKeyboard.Size = new Size(70, 70);
            iconPictureBoxKeyboard.TabIndex = 11;
            iconPictureBoxKeyboard.TabStop = false;
            iconPictureBoxKeyboard.Click += iconPictureBoxKeyboard_Click;
            // 
            // labelUserName
            // 
            labelUserName.AccessibleRole = AccessibleRole.MenuItem;
            labelUserName.AutoSize = true;
            labelUserName.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUserName.Location = new Point(160, 219);
            labelUserName.Name = "labelUserName";
            labelUserName.Size = new Size(70, 30);
            labelUserName.TabIndex = 14;
            labelUserName.Text = "name";
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.BackColor = SystemColors.Control;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(136, 62);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(160, 160);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 15;
            pictureBox1.TabStop = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(452, 443);
            Controls.Add(pictureBox1);
            Controls.Add(labelUserName);
            Controls.Add(iconPictureBoxKeyboard);
            Controls.Add(labelErrorMessage);
            Controls.Add(label3);
            Controls.Add(iconButtonExit);
            Controls.Add(iconButtonLogin);
            Controls.Add(textBoxPassword);
            Font = new Font("Segoe UI", 14F);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login to Toll Gate Management System";
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)iconPictureBoxKeyboard).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBoxPassword;
        private FontAwesome.Sharp.IconButton iconButtonLogin;
        private FontAwesome.Sharp.IconButton iconButtonExit;
        private Label label3;
        private Label labelErrorMessage;
        private FontAwesome.Sharp.IconPictureBox iconPictureBoxKeyboard;
        private Label labelUserName;
        private PictureBox pictureBox1;
    }
}