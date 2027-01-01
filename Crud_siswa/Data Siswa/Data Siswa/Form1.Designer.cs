namespace Data_Siswa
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
            DragPanel = new Panel();
            label1 = new Label();
            Close = new Button();
            Minimize = new Button();
            Maximum = new Button();
            DataSiswa = new DataGridView();
            groupBox1 = new GroupBox();
            FormSiswa = new GroupBox();
            Delete = new Button();
            Update = new Button();
            Submit = new Button();
            JenisKelamin = new ComboBox();
            Jurusan = new ComboBox();
            Nomor_Telepon = new TextBox();
            Kelas = new TextBox();
            NIS = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            NamaSiswa = new TextBox();
            groupBox2 = new GroupBox();
            Search = new Button();
            label8 = new Label();
            SearchSiswa = new TextBox();
            DragPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataSiswa).BeginInit();
            groupBox1.SuspendLayout();
            FormSiswa.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // DragPanel
            // 
            DragPanel.BackColor = Color.MediumTurquoise;
            DragPanel.Controls.Add(label1);
            DragPanel.Controls.Add(Close);
            DragPanel.Controls.Add(Minimize);
            DragPanel.Controls.Add(Maximum);
            DragPanel.Dock = DockStyle.Top;
            DragPanel.Location = new Point(0, 0);
            DragPanel.Name = "DragPanel";
            DragPanel.Size = new Size(1451, 54);
            DragPanel.TabIndex = 0;
            DragPanel.MouseDown += DragPanel_MouseDown;
            DragPanel.MouseMove += DragPanel_MouseMove;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.MediumTurquoise;
            label1.Location = new Point(12, 13);
            label1.Name = "label1";
            label1.Size = new Size(56, 25);
            label1.TabIndex = 4;
            label1.Text = "Siswa";
            // 
            // Close
            // 
            Close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Close.Location = new Point(1391, 8);
            Close.Name = "Close";
            Close.Size = new Size(43, 35);
            Close.TabIndex = 1;
            Close.Text = "X";
            Close.UseVisualStyleBackColor = true;
            Close.Click += Close_Click;
            // 
            // Minimize
            // 
            Minimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Minimize.ForeColor = Color.Black;
            Minimize.Location = new Point(1293, 8);
            Minimize.Name = "Minimize";
            Minimize.Size = new Size(43, 35);
            Minimize.TabIndex = 2;
            Minimize.Text = " –";
            Minimize.UseVisualStyleBackColor = true;
            Minimize.Click += Minimize_Click;
            // 
            // Maximum
            // 
            Maximum.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Maximum.Location = new Point(1342, 8);
            Maximum.Name = "Maximum";
            Maximum.Size = new Size(43, 35);
            Maximum.TabIndex = 3;
            Maximum.Text = " ▭";
            Maximum.UseVisualStyleBackColor = true;
            Maximum.Click += Maximum_Click;
            // 
            // DataSiswa
            // 
            DataSiswa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DataSiswa.BackgroundColor = Color.Azure;
            DataSiswa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataSiswa.Location = new Point(3, 30);
            DataSiswa.Name = "DataSiswa";
            DataSiswa.RowHeadersWidth = 62;
            DataSiswa.Size = new Size(1445, 284);
            DataSiswa.TabIndex = 1;
            DataSiswa.CellContentClick += DataSiswa_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(DataSiswa);
            groupBox1.Location = new Point(0, 60);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1451, 314);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Data Siswa";
            // 
            // FormSiswa
            // 
            FormSiswa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FormSiswa.BackColor = Color.Azure;
            FormSiswa.Controls.Add(Delete);
            FormSiswa.Controls.Add(Update);
            FormSiswa.Controls.Add(Submit);
            FormSiswa.Controls.Add(JenisKelamin);
            FormSiswa.Controls.Add(Jurusan);
            FormSiswa.Controls.Add(Nomor_Telepon);
            FormSiswa.Controls.Add(Kelas);
            FormSiswa.Controls.Add(NIS);
            FormSiswa.Controls.Add(label7);
            FormSiswa.Controls.Add(label6);
            FormSiswa.Controls.Add(label5);
            FormSiswa.Controls.Add(label4);
            FormSiswa.Controls.Add(label3);
            FormSiswa.Controls.Add(label2);
            FormSiswa.Controls.Add(NamaSiswa);
            FormSiswa.Location = new Point(3, 380);
            FormSiswa.Name = "FormSiswa";
            FormSiswa.Size = new Size(974, 384);
            FormSiswa.TabIndex = 3;
            FormSiswa.TabStop = false;
            FormSiswa.Text = "Form Siswa";
            // 
            // Delete
            // 
            Delete.BackColor = Color.Tomato;
            Delete.Location = new Point(396, 319);
            Delete.Name = "Delete";
            Delete.Size = new Size(179, 40);
            Delete.TabIndex = 16;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            Delete.Click += Delete_Click;
            // 
            // Update
            // 
            Update.BackColor = Color.MediumSlateBlue;
            Update.Location = new Point(211, 319);
            Update.Name = "Update";
            Update.Size = new Size(179, 40);
            Update.TabIndex = 15;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = false;
            Update.Click += Update_Click;
            // 
            // Submit
            // 
            Submit.BackColor = Color.DodgerBlue;
            Submit.Location = new Point(23, 319);
            Submit.Name = "Submit";
            Submit.Size = new Size(179, 40);
            Submit.TabIndex = 14;
            Submit.Text = "Submit";
            Submit.UseVisualStyleBackColor = false;
            Submit.Click += Submit_Click;
            // 
            // JenisKelamin
            // 
            JenisKelamin.FormattingEnabled = true;
            JenisKelamin.Items.AddRange(new object[] { "Laki-Laki", "Perempuan" });
            JenisKelamin.Location = new Point(561, 164);
            JenisKelamin.Name = "JenisKelamin";
            JenisKelamin.Size = new Size(257, 33);
            JenisKelamin.TabIndex = 13;
            // 
            // Jurusan
            // 
            Jurusan.FormattingEnabled = true;
            Jurusan.Items.AddRange(new object[] { "AKL", "MPLB", "PPLG", "KULINER" });
            Jurusan.Location = new Point(561, 80);
            Jurusan.Name = "Jurusan";
            Jurusan.Size = new Size(257, 33);
            Jurusan.TabIndex = 12;
            // 
            // Nomor_Telepon
            // 
            Nomor_Telepon.Location = new Point(561, 236);
            Nomor_Telepon.Name = "Nomor_Telepon";
            Nomor_Telepon.Size = new Size(257, 31);
            Nomor_Telepon.TabIndex = 11;
            // 
            // Kelas
            // 
            Kelas.Location = new Point(137, 233);
            Kelas.Name = "Kelas";
            Kelas.Size = new Size(253, 31);
            Kelas.TabIndex = 8;
            // 
            // NIS
            // 
            NIS.Location = new Point(137, 161);
            NIS.Name = "NIS";
            NIS.Size = new Size(253, 31);
            NIS.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(420, 239);
            label7.Name = "label7";
            label7.Size = new Size(135, 25);
            label7.TabIndex = 6;
            label7.Text = "Nomor Telepon";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(420, 167);
            label6.Name = "label6";
            label6.Size = new Size(116, 25);
            label6.TabIndex = 5;
            label6.Text = "Jenis Kelamin";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(420, 88);
            label5.Name = "label5";
            label5.Size = new Size(71, 25);
            label5.TabIndex = 4;
            label5.Text = "Jurusan";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 239);
            label4.Name = "label4";
            label4.Size = new Size(52, 25);
            label4.TabIndex = 3;
            label4.Text = "Kelas";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 167);
            label3.Name = "label3";
            label3.Size = new Size(40, 25);
            label3.TabIndex = 2;
            label3.Text = "NIS";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 88);
            label2.Name = "label2";
            label2.Size = new Size(108, 25);
            label2.TabIndex = 1;
            label2.Text = "Nama Siswa";
            // 
            // NamaSiswa
            // 
            NamaSiswa.Location = new Point(137, 82);
            NamaSiswa.Name = "NamaSiswa";
            NamaSiswa.Size = new Size(253, 31);
            NamaSiswa.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.BackColor = Color.Azure;
            groupBox2.Controls.Add(Search);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(SearchSiswa);
            groupBox2.Location = new Point(977, 380);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(471, 384);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Search Siswa";
            // 
            // Search
            // 
            Search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Search.BackColor = Color.Cyan;
            Search.Location = new Point(316, 77);
            Search.Name = "Search";
            Search.Size = new Size(101, 40);
            Search.TabIndex = 17;
            Search.Text = "Search";
            Search.UseVisualStyleBackColor = false;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(36, 88);
            label8.Name = "label8";
            label8.Size = new Size(108, 25);
            label8.TabIndex = 3;
            label8.Text = "Nama Siswa";
            // 
            // SearchSiswa
            // 
            SearchSiswa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            SearchSiswa.Location = new Point(150, 82);
            SearchSiswa.Name = "SearchSiswa";
            SearchSiswa.Size = new Size(147, 31);
            SearchSiswa.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1451, 776);
            Controls.Add(groupBox2);
            Controls.Add(FormSiswa);
            Controls.Add(groupBox1);
            Controls.Add(DragPanel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            DragPanel.ResumeLayout(false);
            DragPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataSiswa).EndInit();
            groupBox1.ResumeLayout(false);
            FormSiswa.ResumeLayout(false);
            FormSiswa.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel DragPanel;
        private Button Minimize;
        private Button Close;
        private Button Maximum;
        private Label label1;
        private DataGridView DataSiswa;
        private GroupBox groupBox1;
        private GroupBox FormSiswa;
        private TextBox NamaSiswa;
        private TextBox Nomor_Telepon;
        private TextBox Kelas;
        private TextBox NIS;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox JenisKelamin;
        private ComboBox Jurusan;
        private Button Delete;
        private Button Update;
        private Button Submit;
        private GroupBox groupBox2;
        private Button Search;
        private Label label8;
        private TextBox SearchSiswa;
    }
}
