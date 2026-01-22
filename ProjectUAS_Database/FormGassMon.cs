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
    public partial class FormGassMon : Form
    {
        public FormGassMon(User user)
        {
            InitializeComponent();
            userLogin = user;
        }
        public User userLogin;
        private void FormGassMon_Load(object sender, EventArgs e)
        {
            string idUser = userLogin.UserID;
            List<TopUp> listTopUp = TopUp.BacaTopUp(idUser);

            dgvGassMon.DataSource = listTopUp;

            dgvGassMon.Columns["UserTopUp"].Visible = false;
            dgvGassMon.Columns["MetodePembayaran"].Visible = false;
        }
    }
}
