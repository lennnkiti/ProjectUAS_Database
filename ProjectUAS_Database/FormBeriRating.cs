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
        public FormBeriRating(RequestOrder request, User user)
        {
            InitializeComponent();
            requestOrder = request;
            userLogin = user;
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
            else
            {
                int rating = int.Parse(comboBoxRating.SelectedItem.ToString());
                
                string noNotaBaru = NotaGasLivery.GenerateNomorNota();

                NotaGasLivery.TambahData(noNotaBaru, requestOrder.IdRequestOrder, rating);

                RequestOrder.SelesaikanPesanan(requestOrder.IdRequestOrder);

                NotaGasLivery.UpdateRating(requestOrder.IdRequestOrder, rating);

                Driver.UpdateRating(requestOrder.Driver.KodeDriver, rating);

                User.TambahPoinTransaksi(requestOrder.Pemesan, requestOrder.TotalHarga);

                MessageBox.Show("Terima kasih telah memberikan rating!");

                NotaGasLivery notaObjek = new NotaGasLivery();
                notaObjek.NomorNota = noNotaBaru;
                notaObjek.WaktuSelesai = DateTime.Now;
                notaObjek.TotalHarga = requestOrder.TotalHarga;
                notaObjek.MetodePembayaran = requestOrder.MetodePembayaran;
                notaObjek.Request = requestOrder;

                FormNotaUser formNota = new FormNotaUser(notaObjek);
                formNota.userLogin = this.userLogin;
                formNota.Show();

                this.Close();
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
