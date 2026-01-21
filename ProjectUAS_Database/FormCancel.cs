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
    public partial class FormCancel : Form
    {
        RequestOrder requestOrder;
        User userLogin;
        public FormCancel(User user, RequestOrder request)
        {
            InitializeComponent();
            userLogin = user;
            requestOrder = request;
        }

        private void buttonKirim_Click(object sender, EventArgs e)
        {
            string idCancelOrder = CancelOrder.GenerateIdCancelOrder();

            CancelOrder cancel = new CancelOrder(idCancelOrder, requestOrder, comboBoxAlasan.SelectedItem.ToString(), DateTime.Now);

            CancelOrder.TambahData(cancel);
            CancelOrder.BatalkanPesanan(requestOrder);

            MessageBox.Show("Pembatalan order berhasil dikirim.", "Info");
            this.Close();
        }

        private void FormCancel_Load(object sender, EventArgs e)
        {
            requestOrder = RequestOrder.AmbilRequestAktifByUser(userLogin.UserID);
            labelNamaDriver.Text = requestOrder.Driver.UserDriver.Nama;
            labelMerkKendaraan.Text = requestOrder.Kendaraan.MerkKendaraan;
            labelPlatNomor.Text = requestOrder.Kendaraan.PlatNomor;

        }

        private void buttonBatal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
