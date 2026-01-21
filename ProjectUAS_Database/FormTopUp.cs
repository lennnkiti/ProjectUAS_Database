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
    public partial class FormTopUp: Form
    {
        private User userLogin;
        public FormTopUp(User user)
        {
            InitializeComponent();
            userLogin = user;
        }

        private void buttonTopUp_Click(object sender, EventArgs e)
        {
            if (comboBoxTopUp.SelectedItem == null)
            {
                MessageBox.Show("Pilih nominal top up");
                return;
            }

            double nominalTopUp = double.Parse(comboBoxTopUp.SelectedItem.ToString());
            string metodePembayaran = comboBoxMetodePembayaran.SelectedItem.ToString();

            TopUp topup = new TopUp(TopUp.GenerateIdTopUp(), userLogin, nominalTopUp, DateTime.Now, metodePembayaran);

            TopUp.TambahTopUp(topup);
            topup.TopupSaldo(topup);

            userLogin.Saldo += nominalTopUp;

            labelSaldoSekarang.Text = userLogin.Saldo.ToString("N0");

            MessageBox.Show("Top up berhasil!");
            

        }

        private void FormTopUp_Load(object sender, EventArgs e)
        {
            labelNamaUser.Text = userLogin.Nama;
            labelSaldoSekarang.Text = userLogin.Saldo.ToString("C2");
            
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxMetodePembayaran_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
