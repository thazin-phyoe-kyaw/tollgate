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
            PrintButton.Tag = "print";
            PrintButton.Text = "Print";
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
            iconButton2.Location = new Point(318, 38);
            iconButton2.Name = "iconButton2";
            iconButton2.Size = new Size(200, 99);
            iconButton2.TabIndex = 1;
            iconButton2.Tag = "new";
            iconButton2.Text = "New Section";
            iconButton2.TextImageRelation = TextImageRelation.ImageBeforeText;
            iconButton2.UseVisualStyleBackColor = true;
            iconButton2.Click += Button_Click;
            // 
            // SectionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(568, 180);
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
    }
}