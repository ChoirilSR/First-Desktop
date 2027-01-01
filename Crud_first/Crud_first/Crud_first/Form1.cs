using MySql.Data.MySqlClient;
using System.Data;
using System.Reflection.Metadata;

namespace Crud_first
{
    public partial class Form1 : Form
    {
        private string SelectedId = "";

        public Form1()
        {
            InitializeComponent();
            DisplayData();
        }

        // Logika Read Data
        private void DataKaryawan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow line = DataKaryawan.Rows[e.RowIndex];
            SelectedId = line.Cells["id"].Value?.ToString() ?? "";
            NIK.Text = line.Cells["nik"].Value?.ToString() ?? "";
            NamaKaryawan.Text = line.Cells["nama_karyawan"].Value?.ToString() ?? "";
            Jabatan.SelectedItem = line.Cells["jabatan"].Value?.ToString() ?? "";
            Alamat.Text = line.Cells["alamat"].Value?.ToString() ?? "";
            Email.Text = line.Cells["email"].Value?.ToString() ?? "";
            NomorTelpon.Text = line.Cells["no_telpon"].Value?.ToString() ?? "";
        }

        private void DisplayData()
        {
            try
            {
                using (MySqlConnection conn = Config.GetSqlConnection())
                {
                    conn.Open();
                    MySqlDataAdapter da = new MySqlDataAdapter("SELECT * FROM karyawan", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DataKaryawan.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Koneksi:" + ex.Message);
            }
        }

        private void clean()
        {
            NIK.Clear();
            NamaKaryawan.Clear();
            Jabatan.SelectedIndex = -1;
            Alamat.Clear();
            Email.Clear();
            NomorTelpon.Clear();
            SelectedId = "";
        }

        // Logika Insert Data
        private void Submit_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = Config.GetSqlConnection())
                {
                    conn.Open();

                    String sql = "INSERT INTO karyawan (nik, nama_karyawan, jabatan, alamat, email, no_telpon) " +
                                 "VALUES (@nik, @nama_karyawan, @jabatan, @alamat, @email, @no_telpon ) ";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nik", NIK.Text);
                    cmd.Parameters.AddWithValue("@nama_karyawan", NamaKaryawan.Text);
                    cmd.Parameters.AddWithValue("@jabatan", Jabatan.Text);
                    cmd.Parameters.AddWithValue("@alamat", Alamat.Text);
                    cmd.Parameters.AddWithValue("@email", Email.Text);
                    cmd.Parameters.AddWithValue("@no_telpon", NomorTelpon.Text);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Data Karyawan Berhasil Disimpan");
                DisplayData();
                clean();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data Karyawan Gagal Disimpan" + ex.Message);
            }
        }

        // Logika Update Data
        private void Change_Click(object sender, EventArgs e)
        {
            if (SelectedId == "")
            {
                MessageBox.Show("Pilih Dulu Data DI Tabel Yang Ingin DiUbah.");
                return;
            }

            try
            {
                using (MySqlConnection conn = Config.GetSqlConnection())
                {
                    conn.Open();

                    String sql = "UPDATE karyawan " +
                                 "SET nik = @nik, nama_karyawan = @nama_karyawan, jabatan = @jabatan, " +
                                 "alamat = @alamat, email = @email, no_telpon = @no_telpon " +
                                 "WHERE id = @id ";

                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nik", NIK.Text);
                    cmd.Parameters.AddWithValue("@nama_karyawan", NamaKaryawan.Text);
                    cmd.Parameters.AddWithValue("@jabatan", Jabatan.Text);
                    cmd.Parameters.AddWithValue("@alamat", Alamat.Text);
                    cmd.Parameters.AddWithValue("@email", Email.Text);
                    cmd.Parameters.AddWithValue("@no_telpon", NomorTelpon.Text);
                    cmd.Parameters.AddWithValue("@id", SelectedId);
                    cmd.ExecuteNonQuery();

                }
                MessageBox.Show("Data Karyawan Berhasil Di Ubah 😆😆");
                DisplayData();
                clean();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data Karyawan Gagal Di Ubah" + ex.Message);
            }
        }

        // Logika Delete Data
        private void Delete_Click(object sender, EventArgs e)
        {
            if (SelectedId == "")
            {
                MessageBox.Show("Pilih Data Di Tabel Yang Ingin Dihapus.");
                return;
            }

            if (MessageBox.Show("Yakin Hapus Data Karyawan Ini..?", "Konfirmasi..!",
                MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection conn = Config.GetSqlConnection())
                {
                    conn.Open();

                    MySqlCommand cmd = new MySqlCommand("DELETE FROM karyawan WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", SelectedId);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Data Karyawan Berhasil Dihapus");
                DisplayData();
                clean();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data Karyawan Gagal Dihapus" + ex.Message);
            }
        }

        // Logika Search Data
        private void Search_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = Config.GetSqlConnection())
                {
                    conn.Open();

                    String sql = "SELECT * FROM karyawan " +
                                 "WHERE nama_karyawan LIKE @cari OR email LIKE @cari ";

                    MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@cari", "%" + CariData.Text + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DataKaryawan.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Pencarian Data Gagal" + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
