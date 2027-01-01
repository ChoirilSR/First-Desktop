namespace VariabelAndLooping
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
            Pesan = new Button();
            label2 = new Label();
            listBox1 = new ListBox();
            Loop = new Label();
            SuspendLayout();
            // 
            // Pesan
            // 
            Pesan.BackColor = SystemColors.HighlightText;
            Pesan.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Pesan.Location = new Point(30, 154);
            Pesan.Name = "Pesan";
            Pesan.Size = new Size(304, 329);
            Pesan.TabIndex = 0;
            Pesan.Text = "Biografi Saya";
            Pesan.TextAlign = ContentAlignment.TopLeft;
            Pesan.UseVisualStyleBackColor = false;
            Pesan.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.MediumOrchid;
            label2.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(30, 107);
            label2.Name = "label2";
            label2.Size = new Size(220, 28);
            label2.TabIndex = 2;
            label2.Text = "Belajar Variabel";
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(576, 154);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(295, 312);
            listBox1.TabIndex = 3;
            // 
            // Loop
            // 
            Loop.AutoSize = true;
            Loop.BackColor = Color.Cyan;
            Loop.Font = new Font("Consolas", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Loop.Location = new Point(576, 103);
            Loop.Name = "Loop";
            Loop.Size = new Size(207, 28);
            Loop.TabIndex = 4;
            Loop.Text = "Belajar Looping";
            Loop.Click += label1_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1777, 687);
            Controls.Add(Loop);
            Controls.Add(listBox1);
            Controls.Add(label2);
            Controls.Add(Pesan);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Pesan;
        private Label label2;
        private ListBox listBox1;
        private Label Loop;
    }
}
