namespace Crud_first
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
            groupBox1 = new GroupBox();
            DataKaryawan = new DataGridView();
            groupBox2 = new GroupBox();
            Delete = new Button();
            Change = new Button();
            Submit = new Button();
            NomorTelpon = new TextBox();
            Email = new TextBox();
            Alamat = new TextBox();
            Jabatan = new ComboBox();
            NamaKaryawan = new TextBox();
            NIK = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox3 = new GroupBox();
            Search = new Button();
            CariData = new TextBox();
            label7 = new Label();
            panel1 = new Panel();
            Close = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataKaryawan).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(DataKaryawan);
            groupBox1.Location = new Point(2, 37);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1346, 259);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Data Karyawan";
            // 
            // DataKaryawan
            // 
            DataKaryawan.BackgroundColor = Color.White;
            DataKaryawan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DataKaryawan.Location = new Point(0, 30);
            DataKaryawan.Name = "DataKaryawan";
            DataKaryawan.RowHeadersWidth = 62;
            DataKaryawan.Size = new Size(1340, 223);
            DataKaryawan.TabIndex = 0;
            DataKaryawan.CellContentClick += DataKaryawan_CellContentClick;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(Delete);
            groupBox2.Controls.Add(Change);
            groupBox2.Controls.Add(Submit);
            groupBox2.Controls.Add(NomorTelpon);
            groupBox2.Controls.Add(Email);
            groupBox2.Controls.Add(Alamat);
            groupBox2.Controls.Add(Jabatan);
            groupBox2.Controls.Add(NamaKaryawan);
            groupBox2.Controls.Add(NIK);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(2, 291);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(837, 417);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Biodata Karyawan";
            // 
            // Delete
            // 
            Delete.BackColor = Color.Red;
            Delete.Location = new Point(420, 373);
            Delete.Name = "Delete";
            Delete.Size = new Size(182, 34);
            Delete.TabIndex = 14;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            Delete.Click += Delete_Click;
            // 
            // Change
            // 
            Change.BackColor = Color.Gray;
            Change.Location = new Point(221, 373);
            Change.Name = "Change";
            Change.Size = new Size(182, 34);
            Change.TabIndex = 13;
            Change.Text = "Change";
            Change.UseVisualStyleBackColor = false;
            Change.Click += Change_Click;
            // 
            // Submit
            // 
            Submit.BackColor = Color.Aqua;
            Submit.Location = new Point(10, 373);
            Submit.Name = "Submit";
            Submit.Size = new Size(182, 34);
            Submit.TabIndex = 12;
            Submit.Text = "Submit";
            Submit.UseVisualStyleBackColor = false;
            Submit.Click += Submit_Click;
            // 
            // NomorTelpon
            // 
            NomorTelpon.Location = new Point(567, 298);
            NomorTelpon.Name = "NomorTelpon";
            NomorTelpon.Size = new Size(242, 31);
            NomorTelpon.TabIndex = 11;
            // 
            // Email
            // 
            Email.Location = new Point(567, 182);
            Email.Name = "Email";
            Email.Size = new Size(242, 31);
            Email.TabIndex = 10;
            // 
            // Alamat
            // 
            Alamat.Location = new Point(567, 79);
            Alamat.Name = "Alamat";
            Alamat.Size = new Size(242, 31);
            Alamat.TabIndex = 9;
            // 
            // Jabatan
            // 
            Jabatan.DropDownStyle = ComboBoxStyle.DropDownList;
            Jabatan.FormattingEnabled = true;
            Jabatan.Items.AddRange(new object[] { "CEO", "Backend", "Frontend" });
            Jabatan.Location = new Point(155, 298);
            Jabatan.Name = "Jabatan";
            Jabatan.Size = new Size(229, 33);
            Jabatan.TabIndex = 8;
            // 
            // NamaKaryawan
            // 
            NamaKaryawan.Location = new Point(155, 188);
            NamaKaryawan.Name = "NamaKaryawan";
            NamaKaryawan.Size = new Size(229, 31);
            NamaKaryawan.TabIndex = 7;
            // 
            // NIK
            // 
            NIK.Location = new Point(155, 85);
            NIK.Name = "NIK";
            NIK.Size = new Size(229, 31);
            NIK.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(426, 306);
            label6.Name = "label6";
            label6.Size = new Size(126, 25);
            label6.TabIndex = 5;
            label6.Text = "Nomor Telpon";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(426, 188);
            label5.Name = "label5";
            label5.Size = new Size(54, 25);
            label5.TabIndex = 4;
            label5.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(426, 82);
            label4.Name = "label4";
            label4.Size = new Size(68, 25);
            label4.TabIndex = 3;
            label4.Text = "Alamat";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 306);
            label3.Name = "label3";
            label3.Size = new Size(72, 25);
            label3.TabIndex = 2;
            label3.Text = "Jabatan";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 188);
            label2.Name = "label2";
            label2.Size = new Size(139, 25);
            label2.TabIndex = 1;
            label2.Text = "Nama Karyawan";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 82);
            label1.Name = "label1";
            label1.Size = new Size(40, 25);
            label1.TabIndex = 0;
            label1.Text = "NIK";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(Search);
            groupBox3.Controls.Add(CariData);
            groupBox3.Controls.Add(label7);
            groupBox3.Location = new Point(845, 291);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(503, 417);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Pencarian Karyawan";
            // 
            // Search
            // 
            Search.BackColor = Color.SkyBlue;
            Search.Location = new Point(408, 73);
            Search.Name = "Search";
            Search.Size = new Size(89, 34);
            Search.TabIndex = 13;
            Search.Text = "Search";
            Search.UseVisualStyleBackColor = false;
            Search.Click += Search_Click;
            // 
            // CariData
            // 
            CariData.Location = new Point(155, 73);
            CariData.Name = "CariData";
            CariData.Size = new Size(229, 31);
            CariData.TabIndex = 8;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(10, 70);
            label7.Name = "label7";
            label7.Size = new Size(89, 25);
            label7.TabIndex = 7;
            label7.Text = "Cari Data ";
            // 
            // panel1
            // 
            panel1.Controls.Add(Close);
            panel1.Location = new Point(-3, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1357, 40);
            panel1.TabIndex = 3;
            // 
            // Close
            // 
            Close.Location = new Point(1310, 3);
            Close.Name = "Close";
            Close.Size = new Size(35, 34);
            Close.TabIndex = 0;
            Close.Text = "X";
            Close.UseVisualStyleBackColor = true;
            Close.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1351, 712);
            Controls.Add(panel1);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Karyawan";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DataKaryawan).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private TextBox NamaKaryawan;
        private TextBox NIK;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox Jabatan;
        private TextBox NomorTelpon;
        private TextBox Email;
        private TextBox Alamat;
        private DataGridView DataKaryawan;
        private Button Delete;
        private Button Change;
        private Button Submit;
        private Button Search;
        private TextBox CariData;
        private Label label7;
        private Panel panel1;
        private Button Close;
    }
}
