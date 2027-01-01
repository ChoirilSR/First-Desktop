namespace VariabelAndLooping
{
    public partial class Form1 : Form
    {
        // Variabel Field.  
        string nama = "Reza";
        int umur = 17;
        int kelas = 11;
        string jurusan = "PPLG";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Data  Lama Di Bersihkan Saat Tombol Di Klick.
            listBox1.Items.Clear();

            for (int no = 1; no <= 8; no++)
            {
                listBox1.Items.Add(nama); // Mengarahkan Ke ListBox Langsung.
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Pesan.Text = " Belajar Variabel";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Pesan.Text =
                "Biodata Diri : " + "\n" +
                "Nama : " + nama + "\n" +
                "Umur : " + umur + "\n" +
                "Umur : " + kelas + "" + jurusan;
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            Loop.Text = " Belajar Looping";
        }
    }
}
