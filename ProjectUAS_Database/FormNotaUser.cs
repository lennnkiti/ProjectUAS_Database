using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassPOS;

namespace ProjectUAS_Database
{
    public partial class FormNotaUser : Form
    {
        public User userLogin;

        public FormNotaUser()
        {
            InitializeComponent();
            
        }
        public string notaDipilih;
        private void FormNotaUser_Load(object sender, EventArgs e)
        {

            NotaGasLivery nota = NotaGasLivery.AmbilDataNota(notaDipilih);

            // 2. Tambahkan pengecekan null sebelum mengakses properti
            if (nota != null)
            {
                // Pastikan memanggil variabel 'nota', bukan nama class 'notaGasLivery'
                labelNomorNota.Text = nota.NomorNota;
                labelTanggal.Text = nota.WaktuSelesai.ToString("dd MMMM yyyy");
                labelMethodPembayaran.Text = nota.MetodeBayar;
                labelTotalHarga.Text = "Rp " + nota.TotalHarga.ToString("N0");
                labelRating.Text = nota.Rating.ToString();
                labelJenisLayanan.Text = nota.JenisLayanan;

                // Menampilkan biaya tambahan sesuai kondisi boolean dari database
                labelNilaiMB.Text = nota.IsMotorBaru ? "Rp 5.000" : "Rp 0";
                labelNilaiDW.Text = nota.IsDriverWanita ? "Rp 1.500" : "Rp 0";

                // 3. Logika Tampilan Detail khusus GassKan
                if (nota.JenisLayanan == "GasKan")
                {
                    // 1. Munculkan DataGridView (Area Abu-abu)
                   
                    labelBiayaPermintaanDW.Visible = false;
                    labelNilaiDW.Visible = false;
                    labelPermintaanMB.Visible = false;
                    labelNilaiMB.Visible = false;
                    // 2. Ambil List Detail dari Database menggunakan Nomor Nota yang valid
                    List<DetailNotaGasKan> listDetail = DetailNotaGasKan.BacaDetail(nota.NomorNota);

                    // 3. Tampilkan ke DataGridView
                    dataGridViewNota.DataSource = listDetail;

                }
                
            }
            else
            {
                MessageBox.Show("Data nota tidak ditemukan!");
            }
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void dataGridViewNota_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
