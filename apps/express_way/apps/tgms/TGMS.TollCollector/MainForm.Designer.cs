namespace TGMS.TollCollector {
    partial class MainForm {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            labelTollLaneName = new Label();
            label1 = new Label();
            panelTopbar = new Panel();
            label13 = new Label();
            iconPictureBoxUpDown = new FontAwesome.Sharp.IconPictureBox();
            iconPictureBoxUser = new FontAwesome.Sharp.IconPictureBox();
            label2 = new Label();
            iconButtonPlateNumberKeyboard = new FontAwesome.Sharp.IconButton();
            labelNumberPlate = new Label();
            panelBottomAlarm = new Panel();
            ButtonBarrieropen = new Button();
            linkLabelIntellivale = new LinkLabel();
            labelPowerBy = new Label();
            labelDate = new Label();
            labelTime = new Label();
            iconButtonClearData = new FontAwesome.Sharp.IconButton();
            iconButtonLogout = new FontAwesome.Sharp.IconButton();
            vehicleClassLabel = new Label();
            label4 = new Label();
            iconButtonVehicleClassKeyboard1 = new FontAwesome.Sharp.IconButton();
            radioButtonLoaded = new RadioButton();
            radioButtonUnloaded = new RadioButton();
            label5 = new Label();
            label6 = new Label();
            label8 = new Label();
            checkedListBoxExtraCharge = new CheckedListBox();
            iconButtonFree = new FontAwesome.Sharp.IconButton();
            iconButtonPaid = new FontAwesome.Sharp.IconButton();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            checkBoxReverseDirection = new CheckBox();
            labelVideoContainer = new Label();
            comboBox1 = new ComboBox();
            button1 = new Button();
            panelTopbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBoxUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBoxUser).BeginInit();
            panelBottomAlarm.SuspendLayout();
            SuspendLayout();
            // 
            // labelTollLaneName
            // 
            labelTollLaneName.Location = new Point(43, 9);
            labelTollLaneName.Margin = new Padding(4, 0, 4, 0);
            labelTollLaneName.Name = "labelTollLaneName";
            labelTollLaneName.Size = new Size(270, 50);
            labelTollLaneName.TabIndex = 0;
            labelTollLaneName.Text = "0 Mile Tollgate-Lane1";
            labelTollLaneName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(1238, 19);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(86, 28);
            label1.TabIndex = 2;
            label1.Text = "Soe Soe";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelTopbar
            // 
            panelTopbar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelTopbar.BackColor = Color.Azure;
            panelTopbar.Controls.Add(label13);
            panelTopbar.Controls.Add(iconPictureBoxUpDown);
            panelTopbar.Controls.Add(iconPictureBoxUser);
            panelTopbar.Controls.Add(label1);
            panelTopbar.Controls.Add(labelTollLaneName);
            panelTopbar.Location = new Point(1, 1);
            panelTopbar.Margin = new Padding(4);
            panelTopbar.Name = "panelTopbar";
            panelTopbar.Size = new Size(1384, 81);
            panelTopbar.TabIndex = 3;
            panelTopbar.MouseMove += panel_MouseMove;
            // 
            // label13
            // 
            label13.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label13.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            label13.Location = new Point(411, 12);
            label13.Name = "label13";
            label13.Size = new Size(511, 45);
            label13.TabIndex = 13;
            label13.Text = "Toll Gate Management System v5.0";
            label13.TextAlign = ContentAlignment.TopCenter;
            // 
            // iconPictureBoxUpDown
            // 
            iconPictureBoxUpDown.BackColor = Color.Transparent;
            iconPictureBoxUpDown.ForeColor = SystemColors.ControlText;
            iconPictureBoxUpDown.IconChar = FontAwesome.Sharp.IconChar.ArrowAltCircleUp;
            iconPictureBoxUpDown.IconColor = SystemColors.ControlText;
            iconPictureBoxUpDown.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBoxUpDown.IconSize = 41;
            iconPictureBoxUpDown.Location = new Point(4, 13);
            iconPictureBoxUpDown.Margin = new Padding(4);
            iconPictureBoxUpDown.Name = "iconPictureBoxUpDown";
            iconPictureBoxUpDown.Size = new Size(41, 45);
            iconPictureBoxUpDown.TabIndex = 4;
            iconPictureBoxUpDown.TabStop = false;
            // 
            // iconPictureBoxUser
            // 
            iconPictureBoxUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            iconPictureBoxUser.BackColor = Color.Transparent;
            iconPictureBoxUser.ForeColor = SystemColors.MenuHighlight;
            iconPictureBoxUser.IconChar = FontAwesome.Sharp.IconChar.User;
            iconPictureBoxUser.IconColor = SystemColors.MenuHighlight;
            iconPictureBoxUser.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconPictureBoxUser.IconSize = 41;
            iconPictureBoxUser.Location = new Point(1189, 12);
            iconPictureBoxUser.Margin = new Padding(4);
            iconPictureBoxUser.Name = "iconPictureBoxUser";
            iconPictureBoxUser.Size = new Size(41, 45);
            iconPictureBoxUser.TabIndex = 3;
            iconPictureBoxUser.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 102);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(132, 28);
            label2.TabIndex = 4;
            label2.Text = "Number Plate";
            // 
            // iconButtonPlateNumberKeyboard
            // 
            iconButtonPlateNumberKeyboard.BackColor = Color.Transparent;
            iconButtonPlateNumberKeyboard.IconChar = FontAwesome.Sharp.IconChar.Keyboard;
            iconButtonPlateNumberKeyboard.IconColor = Color.Black;
            iconButtonPlateNumberKeyboard.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButtonPlateNumberKeyboard.Location = new Point(386, 90);
            iconButtonPlateNumberKeyboard.Margin = new Padding(4);
            iconButtonPlateNumberKeyboard.Name = "iconButtonPlateNumberKeyboard";
            iconButtonPlateNumberKeyboard.Size = new Size(66, 52);
            iconButtonPlateNumberKeyboard.TabIndex = 6;
            iconButtonPlateNumberKeyboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButtonPlateNumberKeyboard.UseVisualStyleBackColor = false;
            iconButtonPlateNumberKeyboard.Click += iconButtonPlateNumberKeyboard_Click;
            // 
            // labelNumberPlate
            // 
            labelNumberPlate.BorderStyle = BorderStyle.FixedSingle;
            labelNumberPlate.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            labelNumberPlate.Location = new Point(182, 96);
            labelNumberPlate.Margin = new Padding(4, 0, 4, 0);
            labelNumberPlate.Name = "labelNumberPlate";
            labelNumberPlate.Size = new Size(189, 39);
            labelNumberPlate.TabIndex = 7;
            labelNumberPlate.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelBottomAlarm
            // 
            panelBottomAlarm.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelBottomAlarm.BackColor = Color.Azure;
            panelBottomAlarm.Controls.Add(button1);
            panelBottomAlarm.Controls.Add(ButtonBarrieropen);
            panelBottomAlarm.Controls.Add(linkLabelIntellivale);
            panelBottomAlarm.Controls.Add(labelPowerBy);
            panelBottomAlarm.Controls.Add(labelDate);
            panelBottomAlarm.Controls.Add(labelTime);
            panelBottomAlarm.Controls.Add(iconButtonClearData);
            panelBottomAlarm.Controls.Add(iconButtonLogout);
            panelBottomAlarm.Location = new Point(1, 787);
            panelBottomAlarm.Margin = new Padding(4);
            panelBottomAlarm.Name = "panelBottomAlarm";
            panelBottomAlarm.Size = new Size(1384, 97);
            panelBottomAlarm.TabIndex = 8;
            panelBottomAlarm.MouseMove += panel_MouseMove;
            // 
            // ButtonBarrieropen
            // 
            ButtonBarrieropen.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            ButtonBarrieropen.BackColor = Color.PaleTurquoise;
            ButtonBarrieropen.Location = new Point(769, 22);
            ButtonBarrieropen.Name = "ButtonBarrieropen";
            ButtonBarrieropen.Size = new Size(193, 61);
            ButtonBarrieropen.TabIndex = 16;
            ButtonBarrieropen.Text = "Open Barrier";
            ButtonBarrieropen.UseVisualStyleBackColor = false;
            ButtonBarrieropen.Click += ButtonBarrieropen_Click;
            // 
            // linkLabelIntellivale
            // 
            linkLabelIntellivale.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            linkLabelIntellivale.AutoSize = true;
            linkLabelIntellivale.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            linkLabelIntellivale.Location = new Point(110, 62);
            linkLabelIntellivale.Name = "linkLabelIntellivale";
            linkLabelIntellivale.Size = new Size(82, 23);
            linkLabelIntellivale.TabIndex = 15;
            linkLabelIntellivale.TabStop = true;
            linkLabelIntellivale.Text = "Intellivale";
            linkLabelIntellivale.LinkClicked += linkLabelIntellivale_LinkClicked;
            // 
            // labelPowerBy
            // 
            labelPowerBy.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelPowerBy.AutoSize = true;
            labelPowerBy.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            labelPowerBy.Location = new Point(3, 62);
            labelPowerBy.Name = "labelPowerBy";
            labelPowerBy.Size = new Size(98, 23);
            labelPowerBy.TabIndex = 14;
            labelPowerBy.Text = "Powered by";
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(3, 11);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(116, 28);
            labelDate.TabIndex = 12;
            labelDate.Text = "10/10/2023";
            // 
            // labelTime
            // 
            labelTime.AutoSize = true;
            labelTime.Location = new Point(136, 11);
            labelTime.Name = "labelTime";
            labelTime.Size = new Size(122, 28);
            labelTime.TabIndex = 11;
            labelTime.Text = "10:15:20 AM";
            // 
            // iconButtonClearData
            // 
            iconButtonClearData.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            iconButtonClearData.IconChar = FontAwesome.Sharp.IconChar.Xmark;
            iconButtonClearData.IconColor = Color.Black;
            iconButtonClearData.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButtonClearData.ImageAlign = ContentAlignment.MiddleLeft;
            iconButtonClearData.Location = new Point(981, 22);
            iconButtonClearData.Margin = new Padding(4);
            iconButtonClearData.Name = "iconButtonClearData";
            iconButtonClearData.Size = new Size(190, 61);
            iconButtonClearData.TabIndex = 10;
            iconButtonClearData.Text = "Clear Data";
            iconButtonClearData.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButtonClearData.UseVisualStyleBackColor = true;
            iconButtonClearData.Click += iconButtonClearData_Click;
            // 
            // iconButtonLogout
            // 
            iconButtonLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            iconButtonLogout.IconChar = FontAwesome.Sharp.IconChar.ArrowRightFromBracket;
            iconButtonLogout.IconColor = Color.Black;
            iconButtonLogout.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButtonLogout.ImageAlign = ContentAlignment.MiddleLeft;
            iconButtonLogout.Location = new Point(1190, 22);
            iconButtonLogout.Margin = new Padding(4);
            iconButtonLogout.Name = "iconButtonLogout";
            iconButtonLogout.Size = new Size(158, 61);
            iconButtonLogout.TabIndex = 9;
            iconButtonLogout.Text = "Log Out";
            iconButtonLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButtonLogout.UseVisualStyleBackColor = true;
            iconButtonLogout.Click += iconButtonLogout_Click;
            // 
            // vehicleClassLabel
            // 
            vehicleClassLabel.BorderStyle = BorderStyle.FixedSingle;
            vehicleClassLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            vehicleClassLabel.Location = new Point(182, 155);
            vehicleClassLabel.Margin = new Padding(4, 0, 4, 0);
            vehicleClassLabel.Name = "vehicleClassLabel";
            vehicleClassLabel.Size = new Size(189, 39);
            vehicleClassLabel.TabIndex = 10;
            vehicleClassLabel.TextAlign = ContentAlignment.MiddleCenter;
            vehicleClassLabel.UseMnemonic = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 160);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(121, 28);
            label4.TabIndex = 9;
            label4.Text = "Vehicle Class";
            // 
            // iconButtonVehicleClassKeyboard1
            // 
            iconButtonVehicleClassKeyboard1.BackColor = Color.Transparent;
            iconButtonVehicleClassKeyboard1.IconChar = FontAwesome.Sharp.IconChar.Keyboard;
            iconButtonVehicleClassKeyboard1.IconColor = Color.Black;
            iconButtonVehicleClassKeyboard1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButtonVehicleClassKeyboard1.Location = new Point(386, 149);
            iconButtonVehicleClassKeyboard1.Margin = new Padding(4);
            iconButtonVehicleClassKeyboard1.Name = "iconButtonVehicleClassKeyboard1";
            iconButtonVehicleClassKeyboard1.Size = new Size(66, 52);
            iconButtonVehicleClassKeyboard1.TabIndex = 11;
            iconButtonVehicleClassKeyboard1.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButtonVehicleClassKeyboard1.UseVisualStyleBackColor = false;
            iconButtonVehicleClassKeyboard1.Click += iconButtonVehicleClassKeyboard1_Click;
            // 
            // radioButtonLoaded
            // 
            radioButtonLoaded.AutoSize = true;
            radioButtonLoaded.Location = new Point(718, 96);
            radioButtonLoaded.Name = "radioButtonLoaded";
            radioButtonLoaded.Size = new Size(98, 32);
            radioButtonLoaded.TabIndex = 12;
            radioButtonLoaded.TabStop = true;
            radioButtonLoaded.Text = "Loaded";
            radioButtonLoaded.UseVisualStyleBackColor = true;
            // 
            // radioButtonUnloaded
            // 
            radioButtonUnloaded.AutoSize = true;
            radioButtonUnloaded.Location = new Point(836, 96);
            radioButtonUnloaded.Name = "radioButtonUnloaded";
            radioButtonUnloaded.Size = new Size(119, 32);
            radioButtonUnloaded.TabIndex = 13;
            radioButtonUnloaded.TabStop = true;
            radioButtonUnloaded.Text = "Unloaded";
            radioButtonUnloaded.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.BorderStyle = BorderStyle.FixedSingle;
            label5.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(34, 323);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(389, 45);
            label5.TabIndex = 15;
            label5.Text = "0";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 276);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(83, 28);
            label6.TabIndex = 14;
            label6.Text = "Toll Fare";
            // 
            // label8
            // 
            label8.BackColor = Color.MintCream;
            label8.BorderStyle = BorderStyle.FixedSingle;
            label8.FlatStyle = FlatStyle.Flat;
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            label8.Location = new Point(35, 529);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(387, 45);
            label8.TabIndex = 17;
            label8.Text = "0";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // checkedListBoxExtraCharge
            // 
            checkedListBoxExtraCharge.FormattingEnabled = true;
            checkedListBoxExtraCharge.Location = new Point(34, 385);
            checkedListBoxExtraCharge.Name = "checkedListBoxExtraCharge";
            checkedListBoxExtraCharge.Size = new Size(388, 120);
            checkedListBoxExtraCharge.TabIndex = 18;
            // 
            // iconButtonFree
            // 
            iconButtonFree.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            iconButtonFree.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point);
            iconButtonFree.ForeColor = SystemColors.MenuHighlight;
            iconButtonFree.IconChar = FontAwesome.Sharp.IconChar.FaceSmileBeam;
            iconButtonFree.IconColor = Color.Black;
            iconButtonFree.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButtonFree.Location = new Point(21, 592);
            iconButtonFree.Name = "iconButtonFree";
            iconButtonFree.Size = new Size(204, 180);
            iconButtonFree.TabIndex = 19;
            iconButtonFree.Text = "Free";
            iconButtonFree.TextImageRelation = TextImageRelation.ImageAboveText;
            iconButtonFree.UseVisualStyleBackColor = true;
            iconButtonFree.Click += iconButtonFree_Click;
            // 
            // iconButtonPaid
            // 
            iconButtonPaid.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            iconButtonPaid.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point);
            iconButtonPaid.ForeColor = Color.Green;
            iconButtonPaid.IconChar = FontAwesome.Sharp.IconChar.MoneyBillAlt;
            iconButtonPaid.IconColor = Color.Black;
            iconButtonPaid.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButtonPaid.Location = new Point(249, 592);
            iconButtonPaid.Name = "iconButtonPaid";
            iconButtonPaid.Size = new Size(192, 180);
            iconButtonPaid.TabIndex = 20;
            iconButtonPaid.Text = "Paid";
            iconButtonPaid.TextImageRelation = TextImageRelation.ImageAboveText;
            iconButtonPaid.UseVisualStyleBackColor = true;
            iconButtonPaid.Click += iconButtonPaid_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(13, 218);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(136, 28);
            label9.TabIndex = 21;
            label9.Text = "Free Pass Type";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label10.BorderStyle = BorderStyle.FixedSingle;
            label10.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label10.Location = new Point(1225, 93);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(121, 39);
            label10.TabIndex = 24;
            label10.Text = "1200";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            label11.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label11.AutoSize = true;
            label11.Location = new Point(1083, 98);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(114, 28);
            label11.TabIndex = 25;
            label11.Text = "Weight (kg)";
            // 
            // checkBoxReverseDirection
            // 
            checkBoxReverseDirection.AutoSize = true;
            checkBoxReverseDirection.Location = new Point(471, 96);
            checkBoxReverseDirection.Name = "checkBoxReverseDirection";
            checkBoxReverseDirection.Size = new Size(185, 32);
            checkBoxReverseDirection.TabIndex = 26;
            checkBoxReverseDirection.Text = "Reverse Direction";
            checkBoxReverseDirection.UseVisualStyleBackColor = true;
            // 
            // labelVideoContainer
            // 
            labelVideoContainer.AccessibleRole = AccessibleRole.None;
            labelVideoContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelVideoContainer.BorderStyle = BorderStyle.FixedSingle;
            labelVideoContainer.Location = new Point(471, 151);
            labelVideoContainer.Name = "labelVideoContainer";
            labelVideoContainer.Size = new Size(877, 621);
            labelVideoContainer.TabIndex = 27;
            labelVideoContainer.Text = "Camera";
            labelVideoContainer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = SystemColors.MenuBar;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(182, 218);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(239, 36);
            comboBox1.TabIndex = 28;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.BackColor = Color.FromArgb(255, 192, 128);
            button1.Location = new Point(555, 22);
            button1.Name = "button1";
            button1.Size = new Size(193, 61);
            button1.TabIndex = 17;
            button1.Text = "Alarm";
            button1.UseVisualStyleBackColor = false;
            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoSize = true;
            ClientSize = new Size(1387, 883);
            Controls.Add(comboBox1);
            Controls.Add(labelVideoContainer);
            Controls.Add(checkBoxReverseDirection);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(iconButtonPaid);
            Controls.Add(iconButtonFree);
            Controls.Add(checkedListBoxExtraCharge);
            Controls.Add(label8);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(radioButtonUnloaded);
            Controls.Add(radioButtonLoaded);
            Controls.Add(iconButtonVehicleClassKeyboard1);
            Controls.Add(vehicleClassLabel);
            Controls.Add(label4);
            Controls.Add(panelBottomAlarm);
            Controls.Add(labelNumberPlate);
            Controls.Add(iconButtonPlateNumberKeyboard);
            Controls.Add(label2);
            Controls.Add(panelTopbar);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "MainForm";
            Text = "MainForm";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            panelTopbar.ResumeLayout(false);
            panelTopbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)iconPictureBoxUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)iconPictureBoxUser).EndInit();
            panelBottomAlarm.ResumeLayout(false);
            panelBottomAlarm.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTollLaneName;
        private Label label1;
        private Panel panelTopbar;
        private FontAwesome.Sharp.IconPictureBox iconPictureBoxUser;
        private FontAwesome.Sharp.IconPictureBox iconPictureBoxUpDown;
        private Label label2;
        private FontAwesome.Sharp.IconButton iconButtonPlateNumberKeyboard;
        private Label labelNumberPlate;
        private Panel panelBottomAlarm;
        private FontAwesome.Sharp.IconButton iconButtonLogout;
        private FontAwesome.Sharp.IconButton iconButtonClearData;
        private Label labelTime;
        private Label labelDate;
        private Label vehicleClassLabel;
        private Label label4;
        private FontAwesome.Sharp.IconButton iconButtonVehicleClassKeyboard1;
        private RadioButton radioButtonLoaded;
        private RadioButton radioButtonUnloaded;
        private Label label5;
        private Label label6;
        private Label label8;
        private CheckedListBox checkedListBoxExtraCharge;
        private FontAwesome.Sharp.IconButton iconButtonFree;
        private FontAwesome.Sharp.IconButton iconButtonPaid;
        private Label label9;
        private Label label10;
        private Label label11;
        private CheckBox checkBoxReverseDirection;
        private Label label12;
        private Label label13;
        private Label labelPowerBy;
        private LinkLabel linkLabelIntellivale;
        private Label labelVideoContainer;
        private Button ButtonBarrieropen;
        private ComboBox comboBox1;
        private Button button1;
    }
}