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
using System.Configuration;

namespace ProjectUAS_Database
{
    public partial class FormUtama: Form
    {
        
        public FormUtama()
        {
            InitializeComponent();
        }
        public User userLogin;
        private void buttonGassKan_Click(object sender, EventArgs e)
        {

        }

        private void buttonGassSend_Click(object sender, EventArgs e)
        {

        }

        private void buttonGassRide_Click(object sender, EventArgs e)
        {

        }

        private void FormUtama_Load(object sender, EventArgs e)
        {
            this.Hide();
            FormLogin frmLogin = new FormLogin();
            frmLogin.Owner = this;
            frmLogin.ShowDialog();

            if (userLogin == null)
            {
                this.Close();
            }
            else
            {
                this.Show();
            }
        }
    }
}
