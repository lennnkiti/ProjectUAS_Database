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
    public partial class FormDapatDriver: Form
    {
        User userLogin;
        RequestOrder request;
        List<DetailNotaGasKan> listKeranjangBelanja;

        public FormDapatDriver(User user, RequestOrder requestOrder, List<DetailNotaGasKan> listKeranjangBelanja)
        {
            InitializeComponent();
            userLogin = user;
            request = requestOrder;
            this.listKeranjangBelanja = listKeranjangBelanja;
        }

        private void FormDapatDriver_Load(object sender, EventArgs e)
        {
            request = RequestOrder.AmbilPesananDiterima(userLogin.UserID);

            if (request == null)
            {
                MessageBox.Show("Belum ada driver yang menerima pesanan.");
                this.Close();
                return;
            }

            // DRIVER
            labelNamaDriver.Text = request.Driver.UserDriver.Nama;
            labelRatingDriver.Text = "⭐ " + request.Driver.RatingDriver;

            // KENDARAAN
            labelMerkKendaraan.Text = request.Kendaraan.MerkKendaraan;
            labelPlatNomor.Text = request.Kendaraan.PlatNomor;
            labelTahun.Text = request.Kendaraan.TahunProduksi.ToString();

            // PERJALANAN
            labelLokasiAwal.Text = request.LokasiAwal.NamaLokasi;
            labelLokasiAkhir.Text = request.LokasiAkhir.NamaLokasi;
            labelJarakKM.Text = request.JarakKM + " KM";
            labelWaktuRequest.Text = request.WaktuOrder.ToString();
            labelTotalBayar.Text = "Rp " + request.TotalHarga.ToString("N0");
            labelStatusOrder.Text = request.StatusOrder;

        }

        private void buttonSelesai_Click(object sender, EventArgs e)
        {
            // konfirmasi
            DialogResult hasil = MessageBox.Show(
                "Apakah perjalanan sudah selesai?",
                "Konfirmasi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hasil == DialogResult.Yes)
            {

                MessageBox.Show("Perjalanan selesai.");
                double honorDriver = request.TotalHarga * 0.2; // 20% Tips
                Driver.TambahSaldoSistem(request.Driver.KodeDriver, honorDriver);

                MessageBox.Show("Perjalanan selesai. Honor Rp " + honorDriver.ToString("N0") + " masuk ke Saldo Driver.");
                // buka form rating
                // Contoh Logic saat klik tombol "Sampai Tujuan" / "Selesai"

                // Jika GasKan, bawa listKeranjangBelanja yang sudah kita simpan di atas
                if (request.JenisLayanan == "GasKan")
                {
                    // Pass variable global 'listKeranjangBelanja' ke FormBeriRating
                    FormBeriRating frm = new FormBeriRating(request, userLogin, this.listKeranjangBelanja);
                    frm.Show();
                }
                else
                {
                    // Jika GasRide, cukup pass null atau biarkan kosong
                    FormBeriRating frm = new FormBeriRating(request, userLogin);
                    frm.Show();
                }

                this.Close();
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormCancel"];
            if (form == null)
            {
                FormCancel frmCancel = new FormCancel(userLogin, request);
                frmCancel.MdiParent = this.MdiParent;
                frmCancel.Show();
                this.Close();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void buttonReport_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormReport"];
            if (form == null)
            {
                FormReport frmReport = new FormReport(userLogin, request);
                frmReport.MdiParent = this.MdiParent;
                frmReport.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }
    }
}
