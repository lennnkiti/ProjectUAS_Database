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
    public partial class FormBeriRating: Form
    {
        RequestOrder requestOrder;
        User userLogin;
        List<DetailNotaGasKan> listKeranjang;
        public FormBeriRating(RequestOrder request, User user, List<DetailNotaGasKan> listBarang = null)
        {
            InitializeComponent();
            requestOrder = request;
            userLogin = user;
            this.listKeranjang = listBarang;
        }

        private void FormBeriRating_Load(object sender, EventArgs e)
        {
            // DRIVER
            labelNamaDriver.Text = requestOrder.Driver.UserDriver.Nama;
            labelPlatNomor.Text = requestOrder.Kendaraan.PlatNomor;
            labelMerkKendaraan.Text = requestOrder.Kendaraan.MerkKendaraan;
        }

        private void buttonSelesai_Click(object sender, EventArgs e)
        {
            if (comboBoxRatingDriver.SelectedItem == null)
            {
                MessageBox.Show("Silakan pilih rating terlebih dahulu.");
                return;
            }

            try
            {
                int rating = int.Parse(comboBoxRatingDriver.SelectedItem.ToString());

                // === STEP 1: BUAT OBJEK NOTA ===
                NotaGasLivery notaObjek = new NotaGasLivery();
                notaObjek.NomorNota = NotaGasLivery.GenerateNomorNota();
                notaObjek.WaktuSelesai = DateTime.Now;
                notaObjek.Rating = rating;
                notaObjek.Request = this.requestOrder;

                // Pastikan properti ini ada di class NotaGasLivery
                notaObjek.MetodePembayaran = this.requestOrder.MetodePembayaran;

                // === STEP 2: HANDLE DETAIL GASKAN ===
                if (this.requestOrder.JenisLayanan == "GasKan" && this.listKeranjang != null)
                {
                    notaObjek.ListDetailGasKan = this.listKeranjang;
                }

                // === STEP 3: SIMPAN KE DATABASE (PENTING!) ===
                // Method ini harus menyimpan Header ke tnotagaslivery 
                // DAN Detail ke tdetailnotagaskan
                NotaGasLivery.TambahData(notaObjek);

                // === STEP 4: UPDATE STATUS & POIN ===
                RequestOrder.SelesaikanPesanan(requestOrder.IdRequestOrder);
                Driver.UpdateRating(requestOrder.Driver.KodeDriver, rating);
                Tenan.UpdateRating(requestOrder.Tenan.IdTenan, rating);
                User.TambahPoinTransaksi(requestOrder.Pemesan, requestOrder.TotalHarga);

                MessageBox.Show("Pesanan Selesai. Terima kasih!");

                // === STEP 5: BUKA FORM NOTA (PERBAIKAN DI SINI) ===
                FormNotaUser formNota = new FormNotaUser();

                // Oper NomorNota yang baru saja di-generate ke form tujuan
                formNota.notaDipilih = notaObjek.NomorNota;
                formNota.userLogin = this.userLogin;

                formNota.ShowDialog(); // Gunakan ShowDialog agar user menyelesaikan nota dulu
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }
        
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void buttonReport_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormReport"];
            if (form == null)
            {
                FormReport frmReport = new FormReport(userLogin, requestOrder);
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
