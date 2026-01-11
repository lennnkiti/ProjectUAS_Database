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
    public partial class FormDriverTerimaPesanan: Form
    {
        public FormDriverTerimaPesanan(User user)
        {
            InitializeComponent();
            userLogin = user;
        }
        public User userLogin;
        private void FormDriverTerimaPesanan_Load(object sender, EventArgs e)
        {
            dataGridViewPesanan.DataSource = RequestOrderView.BacaData();
            labelDriver.Text = userLogin.Nama;
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            dataGridViewPesanan.DataSource = null;
            dataGridViewPesanan.DataSource = RequestOrderView.BacaData();

        }
    }
}
