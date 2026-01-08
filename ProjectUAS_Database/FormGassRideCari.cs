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
        public FormGassRideCari(RequestOrder req)
        {
            InitializeComponent();
            requestOrder = req;

        }

        private void buttonKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        User userLogin;
        private void buttonPesan_Click(object sender, EventArgs e)
        {
            if (radioButtonCash.Checked)
                requestOrder.MetodeBayar = "Cash";
            else
                requestOrder.MetodeBayar = "Gasmon";

            // CEK SALDO / POIN
            //if (requestOrder.MetodeBayar == "Gasmon")
            //{
            //    if (requestOrder.Pemesan. < request.TotalHarga)
            //    {
            //        MessageBox.Show("Saldo tidak cukup");
            //        return;
            //    }
            //}
            

            // simpan ke DB
            RequestOrder.TambahData(requestOrder);

            MessageBox.Show("Menunggu driver menerima pesanan");
            this.Close();

        }

        private void labelJarak_Click(object sender, EventArgs e)
        {

        }

        private void FormGassRideCari_Load(object sender, EventArgs e)
        {
            double jarak = GasRide.HitungJarak(requestOrder.LokasiAwal, requestOrder.LokasiAkhir);

            requestOrder.JarakKM = Math.Round(jarak, 2);

            // Hitung harga jarak
            double hargaJarak = GasRide.HitungHargaJarak(jarak, DateTime.Now);

            // Tambahan
            double tambahan = 0;
            if (requestOrder.IsRequestWanita) tambahan += 1500;
            if (requestOrder.IsRequestMotorBaru) tambahan += 5000;

            requestOrder.TotalHarga = hargaJarak + tambahan;

            // TAMPIL KE UI
            labelJarak.Text = requestOrder.JarakKM + " KM";
            labelBiayaPerjalanan.Text = "Rp " + hargaJarak.ToString("N0");
            labelBiayaDriverWanita.Text = requestOrder.IsRequestWanita ? "Rp 1.500" : "Rp 0";
            labelBiayaMotorBaru.Text = requestOrder.IsRequestMotorBaru ? "Rp 5.000" : "Rp 0";
            labelTotalBayar.Text = "Rp " + requestOrder.TotalHarga.ToString("N0");
            labelLokasiAwal.Text = requestOrder.LokasiAwal.NamaLokasi;
            labelLokasiTujuan.Text = requestOrder.LokasiAkhir.NamaLokasi;
            labelNamaUser.Text = requestOrder.Pemesan.Nama;
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
