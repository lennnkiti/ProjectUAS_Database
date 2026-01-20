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
    public partial class FormGassRideCari: Form
    {
        private RequestOrder requestOrder;
        private User userLogin;
        public FormGassRideCari(RequestOrder req, User userLogin)
        {
            InitializeComponent();
            requestOrder = req;
            this.userLogin = userLogin;
        }

        private void buttonKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void buttonPesan_Click(object sender, EventArgs e)
        {
            double total = requestOrder.TotalHarga;
            MessageBox.Show("Total bayar: " + total);
            // 1. harus pilih metode bayar
            if (!radioButtonGasmon.Checked && !radioButtonPoin.Checked)
            {
                MessageBox.Show("Pilih metode pembayaran!");
                return;
            }

            // 2. BAYAR SALDO
            if (radioButtonGasmon.Checked)
            {
                if (!userLogin.SaldoCukup(total))
                {
                    MessageBox.Show("Saldo tidak cukup!");
                    return;
                }

                userLogin.KurangiSaldo(total);
            }

            // 3. BAYAR POIN
            else if (radioButtonPoin.Checked)
            {
                if (!userLogin.PoinCukup(total))
                {
                    MessageBox.Show("Poin tidak cukup atau nominal harus kelipatan 5.000!");
                    return;
                }

                userLogin.KurangiPoin(total);
            }
            // simpan ke DB
            RequestOrder.TambahData(requestOrder);
            requestOrder.StatusOrder = "Menunggu";

            MessageBox.Show("Menunggu driver menerima pesanan");
            this.Close();
        }

        private void labelJarak_Click(object sender, EventArgs e)
        {

        }

        private void FormGassRideCari_Load(object sender, EventArgs e)
        {
            requestOrder.HitungTotalHarga();
            // TAMPIL KE UI
            labelJarak.Text = requestOrder.JarakKM + " KM";
            labelBiayaPerjalanan.Text = "Rp " + requestOrder.TotalHarga.ToString("N0");
            labelBiayaDriverWanita.Text = requestOrder.IsRequestWanita ? "Rp 1.500" : "Rp 0";
            labelBiayaMotorBaru.Text = requestOrder.IsRequestMotorBaru ? "Rp 5.000" : "Rp 0";
            labelTotalBayar.Text = "Rp " + requestOrder.TotalHarga.ToString("N0");
            labelLokasiAwal.Text = requestOrder.LokasiAwal.NamaLokasi;
            labelLokasiTujuan.Text = requestOrder.LokasiAkhir.NamaLokasi;
            labelNamaUser.Text = requestOrder.Pemesan.Nama;
            labelSaldo.Text = userLogin.Saldo.ToString("N0");
            labelPoin.Text = userLogin.Poin.ToString("N0");
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
