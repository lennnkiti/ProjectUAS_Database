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
    public partial class FormRekapTransaksiUser : Form
    {
        User userLogin;

        public FormRekapTransaksiUser(User user)
        {
            InitializeComponent();
            userLogin = user;
        }

        private void FormRekapTransaksiUser_Load(object sender, EventArgs e)
        {
            try
            {
                List<TopUp> listRiwayat = TopUp.BacaData(userLogin.UserID);
                dgvRekapGassMon.DataSource = listRiwayat;

               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);
            }
        }

        private void dgvRekapGassMon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
