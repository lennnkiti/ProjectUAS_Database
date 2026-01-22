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
            if (comboBoxRating.SelectedItem == null)
            {
                MessageBox.Show("Silakan pilih rating terlebih dahulu.");
                return;
            }

            try
            {
                int rating = int.Parse(comboBoxRating.SelectedItem.ToString());

                // === STEP 1: BIKIN OBJECT NOTA DULUAN ===
                NotaGasLivery notaObjek = new NotaGasLivery();
                notaObjek.NomorNota = NotaGasLivery.GenerateNomorNota();
                notaObjek.WaktuSelesai = DateTime.Now;
                notaObjek.Rating = rating;

                // Ambil data dari RequestOrder yang udah ada
                notaObjek.Request = this.requestOrder;
                notaObjek.Request.TotalHarga = this.requestOrder.TotalHarga;
                notaObjek.MetodePembayaran = this.requestOrder.MetodePembayaran;

                // === STEP 2: CEK KALAU GASKAN, MASUKIN LIST MAKANANNYA ===
                // GANTI: requestOrder.Kategori --> JADI: requestOrder.JenisLayanan

                if (this.requestOrder.JenisLayanan == "GasKan" && this.listKeranjang != null)
                {
                    notaObjek.ListDetailGasKan = this.listKeranjang;
                }

                // === STEP 3: SIMPAN KE DATABASE (HEADER + DETAIL OTOMATIS) ===
                // Ini akan manggil method pintar yang kita buat sebelumnya di Class NotaGasLivery
                NotaGasLivery.TambahData(notaObjek);


                // === STEP 4: UPDATE STATUS LAINNYA (TETAP PERTAHANKAN INI) ===
                RequestOrder.SelesaikanPesanan(requestOrder.IdRequestOrder);

                // Update Rating Driver
                Driver.UpdateRating(requestOrder.Driver.KodeDriver, rating);

                // Tambah Poin User
                User.TambahPoinTransaksi(requestOrder.Pemesan, requestOrder.TotalHarga);

                MessageBox.Show("Terima kasih telah memberikan rating!");

                // === STEP 5: BUKA FORM NOTA USER ===
                // Pass object notaObjek yang udah lengkap tadi
                FormNotaUser formNota = new FormNotaUser(notaObjek);

                // Kalau di FormNotaUser butuh User Login juga
                formNota.userLogin = this.userLogin;

                formNota.Show();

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
