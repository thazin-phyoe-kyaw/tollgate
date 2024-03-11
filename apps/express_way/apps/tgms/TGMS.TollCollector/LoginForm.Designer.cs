namespace TGMS.TollCollector {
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
            pictureBox1 = new PictureBox();
            label1 = new Label();
            textBoxPassword = new TextBox();
            label2 = new Label();
            iconButtonLogin = new FontAwesome.Sharp.IconButton();
            iconButtonExit = new FontAwesome.Sharp.IconButton();
            label3 = new Label();
            comboBoxUser = new ComboBox();
            labelErrorMessage = new Label();
            iconPictureBoxKeyboard = new FontAwesome.Sharp.IconPictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBoxKeyboard).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logo2_3_white_no_slogan;
            pictureBox1.Location = new Point(168, 75);
            pictureBox1.Margin = new Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 58);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(42, 209);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(132, 32);
            label1.TabIndex = 1;
            label1.Text = "User Name";
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(181, 264);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.PasswordChar = '*';
            textBoxPassword.Size = new Size(159, 39);
            textBoxPassword.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(42, 264);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(111, 32);
            label2.TabIndex = 3;
            label2.Text = "Password";
            // 
            // iconButtonLogin
            // 
            iconButtonLogin.DialogResult = DialogResult.OK;
            iconButtonLogin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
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
            iconButtonExit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            iconButtonExit.IconChar = FontAwesome.Sharp.IconChar.ArrowRightFromBracket;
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
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(58, 27);
            label3.Name = "label3";
            label3.Size = new Size(340, 32);
            label3.TabIndex = 7;
            label3.Text = "Toll Gate Management System";
            // 
            // comboBoxUser
            // 
            comboBoxUser.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxUser.FlatStyle = FlatStyle.Flat;
            comboBoxUser.FormattingEnabled = true;
            comboBoxUser.Location = new Point(181, 209);
            comboBoxUser.Name = "comboBoxUser";
            comboBoxUser.Size = new Size(200, 39);
            comboBoxUser.TabIndex = 8;
            comboBoxUser.SelectedIndexChanged += comboBoxUser_SelectedIndexChanged;
            // 
            // labelErrorMessage
            // 
            labelErrorMessage.AutoSize = true;
            labelErrorMessage.ForeColor = Color.Red;
            labelErrorMessage.Location = new Point(185, 402);
            labelErrorMessage.Name = "labelErrorMessage";
            labelErrorMessage.Size = new Size(65, 32);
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
            iconPictureBoxKeyboard.IconSize = 40;
            iconPictureBoxKeyboard.Location = new Point(345, 264);
            iconPictureBoxKeyboard.Margin = new Padding(2);
            iconPictureBoxKeyboard.Name = "iconPictureBoxKeyboard";
            iconPictureBoxKeyboard.Size = new Size(40, 40);
            iconPictureBoxKeyboard.TabIndex = 11;
            iconPictureBoxKeyboard.TabStop = false;
            iconPictureBoxKeyboard.Click += iconPictureBoxKeyboard_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(452, 443);
            Controls.Add(iconPictureBoxKeyboard);
            Controls.Add(labelErrorMessage);
            Controls.Add(comboBoxUser);
            Controls.Add(label3);
            Controls.Add(iconButtonExit);
            Controls.Add(iconButtonLogin);
            Controls.Add(textBoxPassword);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login to Toll Gate Management System";
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBoxKeyboard).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private TextBox textBoxPassword;
        private Label label2;
        private FontAwesome.Sharp.IconButton iconButtonLogin;
        private FontAwesome.Sharp.IconButton iconButtonExit;
        private Label label3;
        private ComboBox comboBoxUser;
        private Label labelErrorMessage;
        private FontAwesome.Sharp.IconPictureBox iconPictureBoxKeyboard;
    }
}