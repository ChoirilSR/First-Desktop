using MySql.Data.MySqlClient;
using System.Data;

namespace Data_Siswa
{
    public partial class Form1 : Form
    {
        private Point StartingPoint;

        private string SelectedId = "";

        public Form1()
        {
            InitializeComponent();
            DisplayData();
        }

        // Tombol Close
        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Tombol Maximum
        private void Maximum_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }

        // Tombol Minimize
        private void Minimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        // Menggeser Panel 
        private void DragPanel_MouseDown(object sender, MouseEventArgs e)
        {
            StartingPoint = e.Location;
        }

        private void DragPanel_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && this.WindowState == FormWindowState.Normal)
            {
                this.Left += e.X - StartingPoint.X;
                this.Top += e.Y - StartingPoint.Y;
            }
        }

        // Logika Read Data
        private void DataSiswa_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow line = DataSiswa.Rows[e.RowIndex];
            SelectedId = line.Cells["id_siswa"].Value?.ToString() ?? "";
            NamaSiswa.Text = line.Cells["nama_siswa"].Value?.ToString() ?? "";
            NIS.Text = line.Cells["nis"].Value?.ToString() ?? "";
            Kelas.Text = line.Cells["kelas"].Value?.ToString() ?? "";
            Jurusan.Text = line.Cells["jurusan"].Value?.ToString() ?? "";
            JenisKelamin.Text = line.Cells["jenis_kelamin"].Value?.ToString() ?? "";
            Nomor_Telepon.Text = line.Cells["nomor_telepon"].Value?.ToString() ?? "";
        }

        private void DisplayData()
        {
            try
            {
                using (MySqlConnection conn = Config_Siswa.GetSqlConnection())
                {
                    conn.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM siswa", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DataSiswa.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Terhubung Ke koneksi" + ex.Message);
            }
        }

        private void Clean()
        {
            NamaSiswa.Clear();
            NIS.Clear();
            Kelas.Clear();
            Jurusan.SelectedIndex = -1;
            JenisKelamin.SelectedIndex = -1;
            Nomor_Telepon.Clear();
            SelectedId = "";
        }

        // Logika Submit
        private void Submit_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = Config_Siswa.GetSqlConnection())
                {
                    conn.Open();

                    String sql = "INSERT INTO siswa (nama_siswa, nis, kelas, jurusan, jenis_kelamin, nomor_telepon)" +
                                 "VALUES (@nama_siswa, @nis, @kelas, @jurusan, @jenis_kelamin, @nomor_telepon)";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nama_siswa", NamaSiswa.Text);
                    cmd.Parameters.AddWithValue("@nis", NIS.Text);
                    cmd.Parameters.AddWithValue("@kelas", Kelas.Text);
                    cmd.Parameters.AddWithValue("@jurusan", Jurusan.Text);
                    cmd.Parameters.AddWithValue("@jenis_kelamin", JenisKelamin.Text);
                    cmd.Parameters.AddWithValue("@nomor_telepon", Nomor_Telepon.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Data Siswa Berhasil Di Tambahkan");
                DisplayData();
                Clean();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data Siswa Gagal Di Tambahkan" + ex.Message);
            }
        }

        // Update
        private void Update_Click(object sender, EventArgs e)
        {
            if (SelectedId == "")
            {
                MessageBox.Show("Pilih Data Tabel Terlebih Dahulu");
                return;
            }

            try
            {
                using (MySqlConnection conn = Config_Siswa.GetSqlConnection())
                {
                    conn.Open();

                    String sql = "UPDATE siswa " +
                                 "SET nama_siswa = @nama_siswa, nis = @nis, kelas = @kelas, jurusan = @jurusan, jenis_kelamin = @jenis_kelamin, nomor_telepon = @nomor_telepon " +
                                 "WHERE id_siswa = @id";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nama_siswa", NamaSiswa.Text);
                    cmd.Parameters.AddWithValue("@nis", NIS.Text);
                    cmd.Parameters.AddWithValue("@kelas", Kelas.Text);
                    cmd.Parameters.AddWithValue("@jurusan", Jurusan.Text);
                    cmd.Parameters.AddWithValue("@jenis_kelamin", JenisKelamin.Text);
                    cmd.Parameters.AddWithValue("@nomor_telepon", Nomor_Telepon.Text);
                    cmd.Parameters.AddWithValue("@id", SelectedId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Data Siswa Berhasil Di Perbarui");
                DisplayData();
                Clean();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data Siswa Gagal Di Perbarui" + ex.Message);
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (SelectedId == "")
            {
                MessageBox.Show("Pilih Data Tabel Terlebih Dahulu");
                return;
            }

            if (MessageBox.Show("Yakin Hapus Data Siswa Ini...?", "Konfirmasi..!", MessageBoxButtons.YesNo)
                != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn = Config_Siswa.GetSqlConnection())
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand("DELETE FROM siswa WHERE id_siswa = @id", conn);
                    cmd.Parameters.AddWithValue("@id", SelectedId);
                    cmd.ExecuteNonQuery();

                }
                MessageBox.Show("Data Siswa Berhasil Di Hapus");
                DisplayData();
                Clean();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data Siswa Gagal Di Hapus" + ex.Message);
            }
        }
    }
}