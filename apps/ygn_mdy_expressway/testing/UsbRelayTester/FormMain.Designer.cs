namespace UsbRelayTester {
    partial class FormMain
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent() {
            this.tableLayoutPanel1 = new TableLayoutPanel();
            this.buttonFindDevice = new Button();
            this.comboBoxPath = new ComboBox();
            this.buttonConnect = new Button();
            this.buttonOpenAll = new Button();
            this.buttonCloseAll = new Button();
            this.textBoxId = new TextBox();
            this.buttonSetId = new Button();
            this.buttonDisconnect = new Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.buttonFindDevice, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.comboBoxPath, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.buttonConnect, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.buttonOpenAll, 0, 10);
            this.tableLayoutPanel1.Controls.Add(this.buttonCloseAll, 2, 10);
            this.tableLayoutPanel1.Controls.Add(this.textBoxId, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.buttonSetId, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.buttonDisconnect, 1, 1);
            this.tableLayoutPanel1.Dock = DockStyle.Fill;
            this.tableLayoutPanel1.Location = new Point(7, 8);
            this.tableLayoutPanel1.Margin = new Padding(4, 5, 4, 5);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 11;
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle());
            this.tableLayoutPanel1.Size = new Size(551, 676);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // buttonFindDevice
            // 
            this.buttonFindDevice.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.buttonFindDevice.Location = new Point(4, 5);
            this.buttonFindDevice.Margin = new Padding(4, 5, 4, 5);
            this.buttonFindDevice.Name = "buttonFindDevice";
            this.buttonFindDevice.Size = new Size(129, 43);
            this.buttonFindDevice.TabIndex = 0;
            this.buttonFindDevice.Text = "Find Device";
            this.buttonFindDevice.UseVisualStyleBackColor = true;
            this.buttonFindDevice.Click += this.buttonFindDevice_Click;
            // 
            // comboBoxPath
            // 
            this.comboBoxPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.tableLayoutPanel1.SetColumnSpan(this.comboBoxPath, 3);
            this.comboBoxPath.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBoxPath.FormattingEnabled = true;
            this.comboBoxPath.Location = new Point(141, 12);
            this.comboBoxPath.Margin = new Padding(4, 5, 4, 5);
            this.comboBoxPath.Name = "comboBoxPath";
            this.comboBoxPath.Size = new Size(406, 28);
            this.comboBoxPath.TabIndex = 1;
            // 
            // buttonConnect
            // 
            this.buttonConnect.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.buttonConnect.Location = new Point(4, 58);
            this.buttonConnect.Margin = new Padding(4, 5, 4, 5);
            this.buttonConnect.Name = "buttonConnect";
            this.buttonConnect.Size = new Size(129, 35);
            this.buttonConnect.TabIndex = 2;
            this.buttonConnect.Text = "Open Device";
            this.buttonConnect.UseVisualStyleBackColor = true;
            this.buttonConnect.Click += this.buttonConnect_Click;
            // 
            // buttonOpenAll
            // 
            this.buttonOpenAll.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.tableLayoutPanel1.SetColumnSpan(this.buttonOpenAll, 2);
            this.buttonOpenAll.Location = new Point(4, 633);
            this.buttonOpenAll.Margin = new Padding(4, 5, 4, 5);
            this.buttonOpenAll.Name = "buttonOpenAll";
            this.buttonOpenAll.Size = new Size(266, 35);
            this.buttonOpenAll.TabIndex = 4;
            this.buttonOpenAll.Text = "Open All";
            this.buttonOpenAll.UseVisualStyleBackColor = true;
            this.buttonOpenAll.Click += this.buttonOpenAll_Click;
            // 
            // buttonCloseAll
            // 
            this.buttonCloseAll.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.tableLayoutPanel1.SetColumnSpan(this.buttonCloseAll, 2);
            this.buttonCloseAll.Location = new Point(278, 633);
            this.buttonCloseAll.Margin = new Padding(4, 5, 4, 5);
            this.buttonCloseAll.Name = "buttonCloseAll";
            this.buttonCloseAll.Size = new Size(269, 35);
            this.buttonCloseAll.TabIndex = 5;
            this.buttonCloseAll.Text = "Close All";
            this.buttonCloseAll.UseVisualStyleBackColor = true;
            this.buttonCloseAll.Click += this.buttonCloseAll_Click;
            // 
            // textBoxId
            // 
            this.textBoxId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.textBoxId.Location = new Point(278, 62);
            this.textBoxId.Margin = new Padding(4, 5, 4, 5);
            this.textBoxId.MaxLength = 5;
            this.textBoxId.Name = "textBoxId";
            this.textBoxId.Size = new Size(129, 27);
            this.textBoxId.TabIndex = 6;
            this.textBoxId.Text = "00000";
            this.textBoxId.TextAlign = HorizontalAlignment.Center;
            // 
            // buttonSetId
            // 
            this.buttonSetId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.buttonSetId.Location = new Point(415, 58);
            this.buttonSetId.Margin = new Padding(4, 5, 4, 5);
            this.buttonSetId.Name = "buttonSetId";
            this.buttonSetId.Size = new Size(132, 35);
            this.buttonSetId.TabIndex = 7;
            this.buttonSetId.Text = "Rename";
            this.buttonSetId.UseVisualStyleBackColor = true;
            this.buttonSetId.Click += this.buttonSetId_Click;
            // 
            // buttonDisconnect
            // 
            this.buttonDisconnect.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.buttonDisconnect.Location = new Point(141, 58);
            this.buttonDisconnect.Margin = new Padding(4, 5, 4, 5);
            this.buttonDisconnect.Name = "buttonDisconnect";
            this.buttonDisconnect.Size = new Size(129, 35);
            this.buttonDisconnect.TabIndex = 8;
            this.buttonDisconnect.Text = "Close Device";
            this.buttonDisconnect.UseVisualStyleBackColor = true;
            this.buttonDisconnect.Click += this.buttonDisconnect_Click;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new SizeF(8F, 20F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(565, 692);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.Margin = new Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.Padding = new Padding(7, 8, 7, 8);
            this.Text = "USB HID Relay Module Control Demo";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button buttonFindDevice;
        private System.Windows.Forms.ComboBox comboBoxPath;
        private System.Windows.Forms.Button buttonConnect;
        private System.Windows.Forms.Button buttonOpenAll;
        private System.Windows.Forms.Button buttonCloseAll;
        private System.Windows.Forms.TextBox textBoxId;
        private System.Windows.Forms.Button buttonSetId;
        private System.Windows.Forms.Button buttonDisconnect;
    }
}

