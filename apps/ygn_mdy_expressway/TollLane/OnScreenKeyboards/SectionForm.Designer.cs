namespace TollLane.OnScreenKeyboards {
    partial class SectionForm {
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
            PrintButton = new FontAwesome.Sharp.IconButton();
            iconButton2 = new FontAwesome.Sharp.IconButton();
            iconButton1 = new FontAwesome.Sharp.IconButton();
            iconButton3 = new FontAwesome.Sharp.IconButton();
            iconButton4 = new FontAwesome.Sharp.IconButton();
            iconButton5 = new FontAwesome.Sharp.IconButton();
            SuspendLayout();
            // 
            // PrintButton
            // 
            PrintButton.Flip = FontAwesome.Sharp.FlipOrientation.Vertical;
            PrintButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            PrintButton.IconChar = FontAwesome.Sharp.IconChar.Print;
            PrintButton.IconColor = Color.Green;
            PrintButton.IconFont = FontAwesome.Sharp.IconFont.Auto;
            PrintButton.Location = new Point(57, 38);
            PrintButton.Name = "PrintButton";
            PrintButton.Size = new Size(200, 99);
            PrintButton.TabIndex = 0;
            PrintButton.Tag = "1";
            PrintButton.Text = "Print 1";
            PrintButton.TextImageRelation = TextImageRelation.ImageBeforeText;
            PrintButton.UseVisualStyleBackColor = true;
            PrintButton.Click += Button_Click;
            // 
            // iconButton2
            // 
            iconButton2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            iconButton2.IconChar = FontAwesome.Sharp.IconChar.Plus;
            iconButton2.IconColor = Color.Green;
            iconButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton2.Location = new Point(284, 38);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(200, 99);
            iconButton2.TabIndex = 1;
            iconButton2.Tag = "new";
            iconButton2.Text = "New Section";
            iconButton2.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton2.UseVisualStyleBackColor = true;
            iconButton2.Click += Button_Click;
            // 
            // iconButton1
            // 
            iconButton1.Flip = FontAwesome.Sharp.FlipOrientation.Vertical;
            iconButton1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            iconButton1.IconChar = FontAwesome.Sharp.IconChar.Print;
            iconButton1.IconColor = Color.Green;
            iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton1.Location = new Point(57, 147);
            iconButton1.Name = "iconButton1";
            iconButton1.Size = new Size(200, 99);
            iconButton1.TabIndex = 2;
            iconButton1.Tag = "2";
            iconButton1.Text = "Print 2";
            iconButton1.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton1.UseVisualStyleBackColor = true;
            iconButton1.Click += Button_Click;
            // 
            // iconButton3
            // 
            iconButton3.Flip = FontAwesome.Sharp.FlipOrientation.Vertical;
            iconButton3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            iconButton3.IconChar = FontAwesome.Sharp.IconChar.Print;
            iconButton3.IconColor = Color.Green;
            iconButton3.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton3.Location = new Point(284, 147);
            iconButton3.Name = "iconButton3";
            iconButton3.Size = new Size(200, 99);
            iconButton3.TabIndex = 3;
            iconButton3.Tag = "3";
            iconButton3.Text = "Print 3";
            iconButton3.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton3.UseVisualStyleBackColor = true;
            iconButton3.Click += Button_Click;
            // 
            // iconButton4
            // 
            iconButton4.Flip = FontAwesome.Sharp.FlipOrientation.Vertical;
            iconButton4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            iconButton4.IconChar = FontAwesome.Sharp.IconChar.Print;
            iconButton4.IconColor = Color.Green;
            iconButton4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton4.Location = new Point(284, 259);
            iconButton4.Name = "iconButton4";
            iconButton4.Size = new Size(200, 99);
            iconButton4.TabIndex = 5;
            iconButton4.Tag = "5";
            iconButton4.Text = "Print 5";
            iconButton4.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton4.UseVisualStyleBackColor = true;
            iconButton4.Click += Button_Click;
            // 
            // iconButton5
            // 
            iconButton5.Flip = FontAwesome.Sharp.FlipOrientation.Vertical;
            iconButton5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            iconButton5.IconChar = FontAwesome.Sharp.IconChar.Print;
            iconButton5.IconColor = Color.Green;
            iconButton5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconButton5.Location = new Point(57, 259);
            iconButton5.Name = "iconButton5";
            iconButton5.Size = new Size(200, 99);
            iconButton5.TabIndex = 4;
            iconButton5.Tag = "4";
            iconButton5.Text = "Print 4";
            iconButton5.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton5.UseVisualStyleBackColor = true;
            iconButton5.Click += Button_Click;
            // 
            // SectionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(542, 398);
            Controls.Add(iconButton4);
            Controls.Add(iconButton5);
            Controls.Add(iconButton3);
            Controls.Add(iconButton1);
            Controls.Add(iconButton2);
            Controls.Add(PrintButton);
            Name = "SectionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Section";
            ResumeLayout(false);
        }

        #endregion

        private FontAwesome.Sharp.IconButton PrintButton;
        private FontAwesome.Sharp.IconButton iconButton2;
        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton iconButton3;
        private FontAwesome.Sharp.IconButton iconButton4;
        private FontAwesome.Sharp.IconButton iconButton5;
    }
}