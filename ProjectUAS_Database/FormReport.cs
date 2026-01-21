using ClassPOS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectUAS_Database
{
    public partial class FormReport: Form
    {
        RequestOrder requestOrder;
        User userLogin;
        public FormReport(User user, RequestOrder request)
        {
            InitializeComponent();
            userLogin = user;
            requestOrder = request;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormReport_Load(object sender, EventArgs e)
        {
            requestOrder = RequestOrder.AmbilPesananDiterima(userLogin.UserID);

            labelNamaDriver.Text = requestOrder.Driver.UserDriver.Nama;
            labelMerkKendaraan.Text = requestOrder.Kendaraan.MerkKendaraan;
            labelPlatNomor.Text = requestOrder.Kendaraan.PlatNomor;
        }

        private void buttonKirim_Click(object sender, EventArgs e)
        {
            string idReportOrder = ReportOrder.GenerateIdReportOrder();

            ReportOrder report = new ReportOrder(idReportOrder, requestOrder, textBoxLaporan.Text, DateTime.Now);

            ReportOrder.TambahData(report);
            MessageBox.Show("Laporan berhasil dikirim.", "Info");
            this.Close();

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonBatal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelNamaDriver_Click(object sender, EventArgs e)
        {

        }

        private void labelMerkKendaraan_Click(object sender, EventArgs e)
        {

        }

        private void labelPlatNomor_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBoxLaporan_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
