namespace Drawing_Reference_Randomizer
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            btnRandomize = new Button();
            btnModeSwitch1 = new Button();
            btnModeSwitch2 = new Button();
            pictureBoxCharacter = new PictureBox();
            btnCopyToClipboard = new Button();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCharacter).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 154);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(408, 566);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnRandomize
            // 
            btnRandomize.Location = new Point(288, 12);
            btnRandomize.Name = "btnRandomize";
            btnRandomize.Size = new Size(132, 75);
            btnRandomize.TabIndex = 1;
            btnRandomize.Text = "Randomize";
            btnRandomize.UseVisualStyleBackColor = false;
            btnRandomize.Click += btnRandomize_Click_1;
            // 
            // btnModeSwitch1
            // 
            btnModeSwitch1.Location = new Point(12, 12);
            btnModeSwitch1.Name = "btnModeSwitch1";
            btnModeSwitch1.Size = new Size(132, 75);
            btnModeSwitch1.TabIndex = 2;
            btnModeSwitch1.Text = "Reference";
            btnModeSwitch1.UseVisualStyleBackColor = false;
            btnModeSwitch1.Click += btnModeSwitch1_Click_1;
            // 
            // btnModeSwitch2
            // 
            btnModeSwitch2.Location = new Point(150, 12);
            btnModeSwitch2.Name = "btnModeSwitch2";
            btnModeSwitch2.Size = new Size(132, 75);
            btnModeSwitch2.TabIndex = 3;
            btnModeSwitch2.Text = "Reference + Character";
            btnModeSwitch2.UseVisualStyleBackColor = false;
            btnModeSwitch2.Click += btnModeSwitch2_Click_1;
            // 
            // pictureBoxCharacter
            // 
            pictureBoxCharacter.Location = new Point(426, 154);
            pictureBoxCharacter.Name = "pictureBoxCharacter";
            pictureBoxCharacter.Size = new Size(408, 566);
            pictureBoxCharacter.TabIndex = 4;
            pictureBoxCharacter.TabStop = false;
            // 
            // btnCopyToClipboard
            // 
            btnCopyToClipboard.Location = new Point(426, 12);
            btnCopyToClipboard.Name = "btnCopyToClipboard";
            btnCopyToClipboard.Size = new Size(132, 75);
            btnCopyToClipboard.TabIndex = 5;
            btnCopyToClipboard.Text = "Copy to clipboard";
            btnCopyToClipboard.UseVisualStyleBackColor = false;
            btnCopyToClipboard.Click += btnCopyToClipboard_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.Location = new Point(12, 104);
            label1.Name = "label1";
            label1.Size = new Size(120, 32);
            label1.TabIndex = 6;
            label1.Text = "Reference";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F);
            label2.Location = new Point(426, 104);
            label2.Name = "label2";
            label2.Size = new Size(115, 32);
            label2.TabIndex = 7;
            label2.Text = "Character";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(843, 732);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCopyToClipboard);
            Controls.Add(pictureBoxCharacter);
            Controls.Add(btnModeSwitch2);
            Controls.Add(btnModeSwitch1);
            Controls.Add(btnRandomize);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Drawing Reference Randomizer";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCharacter).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnRandomize;
        private Button btnModeSwitch1;
        private Button btnModeSwitch2;
        private PictureBox pictureBoxCharacter;
        private Button btnCopyToClipboard;
        private Label label1;
        private Label label2;
    }
}
