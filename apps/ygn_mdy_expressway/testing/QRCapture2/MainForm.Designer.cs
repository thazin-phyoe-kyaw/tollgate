namespace QRCapture2 {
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
            button8 = new Button();
            button7 = new Button();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            buttonClear = new Button();
            labelQR = new Label();
            SuspendLayout();
            // 
            // button8
            // 
            button8.Location = new Point(446, 295);
            button8.Name = "button8";
            button8.Size = new Size(103, 79);
            button8.TabIndex = 26;
            button8.Text = "button8";
            button8.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Location = new Point(307, 295);
            button7.Name = "button7";
            button7.Size = new Size(103, 79);
            button7.TabIndex = 25;
            button7.Text = "button7";
            button7.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(163, 295);
            button6.Name = "button6";
            button6.Size = new Size(103, 79);
            button6.TabIndex = 24;
            button6.Text = "button6";
            button6.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(26, 295);
            button5.Name = "button5";
            button5.Size = new Size(103, 79);
            button5.TabIndex = 23;
            button5.Text = "button5";
            button5.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(446, 178);
            button4.Name = "button4";
            button4.Size = new Size(103, 79);
            button4.TabIndex = 22;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(307, 178);
            button3.Name = "button3";
            button3.Size = new Size(103, 79);
            button3.TabIndex = 21;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(163, 178);
            button2.Name = "button2";
            button2.Size = new Size(103, 79);
            button2.TabIndex = 20;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(26, 178);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(103, 79);
            buttonClear.TabIndex = 19;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // labelQR
            // 
            labelQR.BorderStyle = BorderStyle.FixedSingle;
            labelQR.Location = new Point(26, 27);
            labelQR.Name = "labelQR";
            labelQR.Size = new Size(403, 109);
            labelQR.TabIndex = 18;
            labelQR.Text = "QR";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(825, 645);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(buttonClear);
            Controls.Add(labelQR);
            Name = "MainForm";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button button8;
        private Button button7;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button buttonClear;
        private Label labelQR;
    }
}
