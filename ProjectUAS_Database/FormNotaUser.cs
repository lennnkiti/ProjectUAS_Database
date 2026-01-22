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
        public NotaGasLivery notaGasLivery;
        public FormNotaUser(NotaGasLivery nota)
        {
            InitializeComponent();
            notaGasLivery = nota;
        }

        private void FormNotaUser_Load(object sender, EventArgs e)
        {
            labelNomorNota.Text = notaGasLivery.NomorNota;
            labelTanggal.Text = notaGasLivery.WaktuSelesai.ToString("dd MMMM yyyy");
            labelMethodPembayaran.Text = notaGasLivery.MetodePembayaran;
            labelTotalHarga.Text = "Rp " + notaGasLivery.TotalHarga.ToString("N0");

            if (notaGasLivery.Request.IsRequestWanita == true)
            {
                labelBiayaPermintaanDW.Visible = true;
                labelNilaiDW.Visible = true;
            }
            else
            {
                labelBiayaPermintaanDW.Visible = false;
                labelNilaiDW.Visible = false;
            }

            if (notaGasLivery.Request != null)
            {
                labelJenisLayanan.Text = notaGasLivery.Request.JenisLayanan; // Munculin GasKan/GasRide
            }

            labelRating.Text = notaGasLivery.Rating.ToString() + " / 5";

            if (notaGasLivery.Request.IsRequestMotorBaru == true)
            {
                labelPermintaanMB.Visible = true;
                labelNilaiMB.Visible = true;
            }
            else
            {
                labelPermintaanMB.Visible = false;
                labelNilaiMB.Visible = false;
            }

            dataGridView1.Columns.Clear();

            // Tambah Kolom Manual (Nama Kolom, Header Text)
            dataGridView1.Columns.Add("NamaBarang", "Nama Barang");
            dataGridView1.Columns.Add("Jumlah", "Qty");
            dataGridView1.Columns.Add("Harga", "Harga");
            dataGridView1.Columns.Add("SubTotal", "Subtotal");

            // Atur Lebar Kolom (Opsional)
            dataGridView1.Columns["NamaBarang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridView1.Columns["Jumlah"].Width = 50;
            dataGridView1.Columns["Harga"].DefaultCellStyle.Format = "N0"; // Format ribuan
            dataGridView1.Columns["SubTotal"].DefaultCellStyle.Format = "N0";

            // Biar gak bisa diedit user
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;

            // Cek apakah ada list belanjaan? (Khusus GasKan)
            if (notaGasLivery.ListDetailGasKan != null && notaGasLivery.ListDetailGasKan.Count > 0)
            {
                dataGridView1.Visible = true; // Munculkan grid
                dataGridView1.Rows.Clear();   // Bersihkan data lama

                foreach (DetailNotaGasKan detail in notaGasLivery.ListDetailGasKan)
                {
                    // Masukkan data ke Grid row per row
                    // Pastikan urutannya sama dengan kolom yang dibuat di bawah
                    dataGridView1.Rows.Add(
                        detail.Menu,     // Kolom 0: Nama
                        detail.Jumlah,         // Kolom 1: Jumlah
                        detail.HargaSatuan,          // Kolom 2: Harga Satuan
                        detail.SubTotal        // Kolom 3: Subtotal
                    );
                }
            }
        }

        private void FormatDataGridView()
        {
            
        }
        // Contoh method di dalam FormNotaUser.cs
        // Asumsi kamu punya object 'notaAktif' atau 'requestAktif' yang dilempar ke form ini

        public void TampilkanNota(NotaGasLivery nota)
        {
            // Tampilkan data Header (Label-label yang ada di form)
            labelNomorNota.Text = nota.NomorNota;
            labelTanggal.Text = nota.WaktuSelesai.ToString("dd MMMM yyyy");
            labelMethodPembayaran.Text = nota.MetodePembayaran;
            labelTotalHarga.Text = "Rp " + nota.TotalHarga.ToString("N0");
            // ... isi label lain sesuai kebutuhan ...

            // === LOGIC TAMPILIN GRID ===

            // Cek Jenis Layanan dari RequestOrder
            // Pastikan di class RequestOrder ada property 'Kategori' atau 'JenisLayanan'
            // Contoh: if (nota.Request.Kategori == "GasKan") 

            string jenisLayanan = nota.Request.JenisLayanan; // Sesuaikan nama property di classmu

            if (jenisLayanan == "GasKan")
            {
                // Kalo GasKan: TAMPILKAN GRID & ISI DATANYA
                dataGridView1.Visible = true;

                // Ambil data detail makanan dari database berdasarkan nomor nota
                dataGridView1.DataSource = DetailNotaGasKan.BacaDataUntukGrid(nota.NomorNota);

                // Atur lebar kolom biar rapi (Opsional)
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            else if (jenisLayanan == "GasRide")
            {
                // Kalo GasRide: SEMBUNYIKAN GRID
                dataGridView1.Visible = false;

                // Opsional: Kecilin tinggi form biar ga ada ruang kosong melompong
                this.Height = 400; // Sesuaikan angkanya
            }
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
