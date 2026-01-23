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
    public partial class FormGassLiveryCari: Form
    {
        private RequestOrder requestOrder;
        private User userLogin;
        List<DetailPesanan> listPesanan;
        public FormGassLiveryCari(RequestOrder req, User userLogin)
        {
            InitializeComponent();
            requestOrder = req;
            this.userLogin = userLogin;
            this.listPesanan = null;
        }
        public FormGassLiveryCari(RequestOrder req, User userLogin, List<DetailPesanan> pesanan)
        {
            InitializeComponent();
            requestOrder = req;
            this.userLogin = userLogin;
            this.listPesanan = pesanan;
        }

        private void buttonKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void buttonPesan_Click(object sender, EventArgs e)
        {
            double total = requestOrder.TotalHarga;
            if (!radioButtonGasmon.Checked && !radioButtonPoin.Checked)
            {
                MessageBox.Show("Pilih metode pembayaran!");
                return;
            }

            // ... (Logika pengecekan Saldo/Poin yang sudah ada) ...

            // 1. Simpan RequestOrder ke DB
            RequestOrder.TambahData(requestOrder);

            // 2. KHUSUS GASKAN: Simpan Nota dan Detail Makanan
            if (requestOrder.JenisLayanan == "GasKan" && listPesanan != null)
            {
                // Buat Header Nota
                NotaGasLivery nota = new NotaGasLivery();
                nota.NomorNota = NotaGasLivery.GenerateNomorNota();
                nota.Request = requestOrder;
                nota.Rating = 0; // Awalnya 0

                // Konversi List Pesanan ke format Detail Nota
                List<DetailNotaGasKan> listSimpan = new List<DetailNotaGasKan>();
                foreach (DetailPesanan dp in listPesanan)
                {
                    DetailNotaGasKan dnk = new DetailNotaGasKan();
                    dnk.Menu = new MenuMakanan();
                    dnk.Menu.IdMenu = dp.KodeMenu; // Ini ID yang akan masuk ke DB
                    dnk.Jumlah = dp.JumlahPesan;
                    dnk.HargaSatuan = dp.HargaMenu;
                    dnk.SubTotal = dp.Subtotal;
                    listSimpan.Add(dnk);
                }
                nota.ListDetailGasKan = listSimpan;

                // Panggil method simpan di class Nota (yang otomatis simpan detailnya)
                NotaGasLivery.TambahData(nota);
            }

            // 3. Simpan Transaksi Pembayaran (TopUp)
            TopUp topup = new TopUp(TopUp.GenerateIdTopUp(), userLogin, total, DateTime.Now, requestOrder.MetodePembayaran);
            TopUp.TambahTransaksi(topup);

            MessageBox.Show("Pesanan berhasil disimpan. Menunggu driver.");
            this.Close();
        }

        private void labelJarak_Click(object sender, EventArgs e)
        {

        }

        private void FormGassRideCari_Load(object sender, EventArgs e)
        {
            if (requestOrder.JenisLayanan == "GasRide")
            {
                if (userLogin.Gender == "Wanita")
                {
                    labelDriverWanita.Visible = true;
                    labelBiayaDriverWanita.Visible = true;
                    labelRPDriverWanita.Visible = true;
                }
                else
                {
                    labelDriverWanita.Visible = false;
                    labelBiayaDriverWanita.Visible = false;
                    labelRPDriverWanita.Visible = false;
                }
                requestOrder.HitungTotalHargaGassRide();
                // TAMPIL KE UI
                dgvDataDetailPesanan.Visible = false;
                labelJarak.Text = requestOrder.JarakKM + " KM";
                labelBiayaPerjalanan.Text = requestOrder.HargaJarak.ToString("N0");
                labelBiayaDriverWanita.Text = requestOrder.IsRequestWanita ? "1.500" : "0";
                labelBiayaMotorBaru.Text = requestOrder.IsRequestMotorBaru ? "5.000" : "0";
                labelTotalBayar.Text = requestOrder.TotalHarga.ToString("N0");
                labelLokasiAwal.Text = requestOrder.LokasiAwal.NamaLokasi;
                labelLokasiTujuan.Text = requestOrder.LokasiAkhir.NamaLokasi;
                labelNamaUser.Text = requestOrder.Pemesan.Nama;
                labelSaldo.Text = userLogin.Saldo.ToString("N0");
                labelPoin.Text = userLogin.Poin.ToString("N0");
            }
            else if (requestOrder.JenisLayanan == "GasKan")
            {
                double totalMakanan = 0;
                foreach (DetailPesanan p in listPesanan)
                {
                    totalMakanan += p.Subtotal;
                }

                requestOrder.HitungTotalHargaGassKan(totalMakanan);
                // TAMPIL KE UI
                // Karena ini pesanan baru, kita tampilkan listPesanan (keranjang belanja)
                dgvDataDetailPesanan.DataSource = null;
                dgvDataDetailPesanan.DataSource = listPesanan;
                dgvDataDetailPesanan.Visible = true;
                // TAMPIL KE UI
             

                labelJarak.Text = requestOrder.JarakKM + " KM";
                labelBiayaPerjalanan.Text = "Rp " + requestOrder.HargaJarak.ToString("N0");
                labelBiayaDriverWanita.Visible = false;
                labelRPDriverWanita.Visible = false;
                labelDriverWanita.Visible = false;
                labelBiayaMotorBaru.Visible = false;
                labelMotorBaru.Visible = false;
                labelTotalBayar.Text = "Rp " + requestOrder.TotalHarga.ToString("N0");
                labelLokasiAwal.Text = requestOrder.LokasiAwal.NamaLokasi;
                labelLokasiTujuan.Text = requestOrder.LokasiAkhir.NamaLokasi;
                labelNamaUser.Text = requestOrder.Pemesan.Nama;
                labelSaldo.Text = userLogin.Saldo.ToString("N0");
                labelPoin.Text = userLogin.Poin.ToString("N0");
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void labelBiayaPerjalanan_Click(object sender, EventArgs e)
        {

        }

        private void dgvDataDetailPesanan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // 1. Ambil Nomor Nota dari Grid Utama (Master) menggunakan Index 0
                string noNota = dgvDataDetailPesanan.Rows[e.RowIndex].Cells[0].Value.ToString();

                // 2. Ambil data dari database melalui Class (Tanpa 'var')
                List<DetailNotaGasKan> listDetail = DetailNotaGasKan.BacaDetail(noNota);
                if (requestOrder.StatusOrder == "Menunggu") return;
                // 3. Tampilkan ke Grid Detail
                dgvDataDetailPesanan.DataSource = null;
                dgvDataDetailPesanan.DataSource = listDetail; // GUNAKAN HASIL DARI DATABASE

                // 4. Update Label Total (Opsional)
                double totalNota = 0;
                foreach (DetailNotaGasKan d in listDetail)
                {
                    totalNota += d.SubTotal;
                }
                labelTotalBayar.Text = "Rp " + totalNota.ToString("N0");
            }
        }
    }
}
