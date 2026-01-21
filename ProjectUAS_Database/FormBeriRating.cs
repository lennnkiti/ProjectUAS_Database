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
        public FormBeriRating(RequestOrder request)
        {
            InitializeComponent();
            requestOrder = request;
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
                NotaGasLivery.TambahData(NotaGasLivery.GenerateNomorNota(), requestOrder.IdRequestOrder, rating);

                RequestOrder.SelesaikanPesanan(requestOrder.IdRequestOrder);

                NotaGasLivery.UpdateRating(requestOrder.IdRequestOrder, rating);

                Driver.UpdateRating(requestOrder.Driver.KodeDriver, rating);

                User.TambahPoinTransaksi(requestOrder.Pemesan, requestOrder.TotalHarga);

                MessageBox.Show("Terima kasih telah memberikan rating!");

                

                this.Close();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
