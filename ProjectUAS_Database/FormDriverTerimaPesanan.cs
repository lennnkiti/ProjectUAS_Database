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
        public FormDriverTerimaPesanan(User driver)
        {
            InitializeComponent();
            driverLogin = driver;
        }
        public User driverLogin;
        private void FormDriverTerimaPesanan_Load(object sender, EventArgs e)
        {
            labelDriver.Text = driverLogin.Nama;
        }
    }
}
