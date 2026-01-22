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

            if (comboBoxAlasan.SelectedItem.ToString() == "Other")
            {
                CancelOrder cancel = new CancelOrder(idCancelOrder, requestOrder, textBoxOtherReason.Text, DateTime.Now);
                CancelOrder.TambahData(cancel);
                CancelOrder.BatalkanPesanan(requestOrder);
            }
            else
            {
                CancelOrder cancel = new CancelOrder(idCancelOrder, requestOrder, comboBoxAlasan.SelectedItem.ToString(), DateTime.Now);
                CancelOrder.TambahData(cancel);
                CancelOrder.BatalkanPesanan(requestOrder);
            }
            userLogin.UpdateSaldoUser(requestOrder.TotalHarga, userLogin.UserID);
            TopUp topup = new TopUp(TopUp.GenerateIdTopUp(), userLogin, requestOrder.TotalHarga, DateTime.Now, "Refund");

            TopUp.TambahTopUp(topup);
            MessageBox.Show("Pembatalan order berhasil dikirim.", "Info");
            this.Close();
        }

        private void FormCancel_Load(object sender, EventArgs e)
        {
            requestOrder = RequestOrder.AmbilPesananDiterima(userLogin.UserID);
            labelNamaDriver.Text = requestOrder.Driver.UserDriver.Nama;
            labelMerkKendaraan.Text = requestOrder.Kendaraan.MerkKendaraan;
            labelPlatNomor.Text = requestOrder.Kendaraan.PlatNomor;
            textBoxOtherReason.Visible = false;
        }

        private void buttonBatal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBoxAlasan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxAlasan.SelectedItem.ToString() == "Other")
            {
                textBoxOtherReason.Visible = true;
            }
            else
            {
                textBoxOtherReason.Visible = false;
            }
        }
    }
}
