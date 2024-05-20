namespace QRCapture {
    partial class Form1 {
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
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // button8
            // 
            button8.Location = new Point(446, 290);
            button8.Name = "button8";
            button8.Size = new Size(103, 79);
            button8.TabIndex = 17;
            button8.Text = "button8";
            button8.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Location = new Point(307, 290);
            button7.Name = "button7";
            button7.Size = new Size(103, 79);
            button7.TabIndex = 16;
            button7.Text = "button7";
            button7.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(163, 290);
            button6.Name = "button6";
            button6.Size = new Size(103, 79);
            button6.TabIndex = 15;
            button6.Text = "button6";
            button6.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(26, 290);
            button5.Name = "button5";
            button5.Size = new Size(103, 79);
            button5.TabIndex = 14;
            button5.Text = "button5";
            button5.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(446, 173);
            button4.Name = "button4";
            button4.Size = new Size(103, 79);
            button4.TabIndex = 13;
            button4.Text = "button4";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(307, 173);
            button3.Name = "button3";
            button3.Size = new Size(103, 79);
            button3.TabIndex = 12;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(163, 173);
            button2.Name = "button2";
            button2.Size = new Size(103, 79);
            button2.TabIndex = 11;
            button2.Text = "button2";
            button2.UseVisualStyleBackColor = true;
            // 
            // buttonClear
            // 
            buttonClear.Location = new Point(26, 173);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(103, 79);
            buttonClear.TabIndex = 10;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // labelQR
            // 
            labelQR.BorderStyle = BorderStyle.FixedSingle;
            labelQR.Location = new Point(26, 22);
            labelQR.Name = "labelQR";
            labelQR.Size = new Size(403, 109);
            labelQR.TabIndex = 9;
            labelQR.Text = "QR";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(26, 455);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(403, 136);
            textBox1.TabIndex = 18;
            textBox1.KeyDown += textBox1_KeyDown;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 652);
            Controls.Add(textBox1);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(buttonClear);
            Controls.Add(labelQR);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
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
        private TextBox textBox1;
    }
}
