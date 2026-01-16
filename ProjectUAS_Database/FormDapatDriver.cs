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
        public FormDapatDriver(User user)
        {
            InitializeComponent();
            userLogin = user;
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
            labelTotalBayar.Text = "Rp " + request.TotalHarga.ToString("N0");
            labelStatusOrder.Text = request.StatusOrder;
        }

        private void buttonSelesai_Click(object sender, EventArgs e)
        {

        }
    }
}
