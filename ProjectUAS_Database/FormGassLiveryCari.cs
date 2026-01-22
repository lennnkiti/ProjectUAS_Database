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
            MessageBox.Show("Total bayar: " + total);
            // 1. harus pilih metode bayar
            

            // 2. BAYAR SALDO
            if (radioButtonGasmon.Checked)
            {
                if (!userLogin.SaldoCukup(total))
                {
                    MessageBox.Show("Saldo tidak cukup!");
                    return;
                }
                requestOrder.MetodePembayaran = "GasMon";
                userLogin.KurangiSaldo(total);
                requestOrder.StatusOrder = "Menunggu";
            }

            // 3. BAYAR POIN
            else if (radioButtonPoin.Checked)
            {
                if (!userLogin.PoinCukup(total))
                {
                    MessageBox.Show("Poin tidak cukup atau nominal harus kelipatan 5.000!");
                    return;
                }
                requestOrder.MetodePembayaran = "Poin";
                userLogin.KurangiPoin(total);
                requestOrder.StatusOrder = "Menunggu";
            }
            // simpan ke DB
            RequestOrder.TambahData(requestOrder);
            TopUp topup = new TopUp(TopUp.GenerateIdTopUp(), userLogin, total, DateTime.Now, requestOrder.MetodePembayaran);

            TopUp.TambahTransaksi(topup);

            MessageBox.Show("Menunggu driver menerima pesanan");
            this.Close();
        }

        private void labelJarak_Click(object sender, EventArgs e)
        {

        }

        private void FormGassRideCari_Load(object sender, EventArgs e)
        {
            if(requestOrder.JenisLayanan == "GasRide")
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
                labelJarak.Text = requestOrder.JarakKM + " KM";
                labelBiayaPerjalanan.Text = requestOrder.TotalHarga.ToString("N0");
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
                labelJarak.Text = requestOrder.JarakKM + " KM";
                labelBiayaPerjalanan.Text = "Rp " + requestOrder.TotalHarga.ToString("N0");
                labelBiayaDriverWanita.Visible = false;
                labelRPDriverWanita.Visible = false;
                labelDriverWanita.Visible = false;
                labelBiayaMotorBaru.Visible = false;
                labelBiayaMotorBaru.Visible = false;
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
    }
}
