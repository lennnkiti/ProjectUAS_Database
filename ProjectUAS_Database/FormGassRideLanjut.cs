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
    public partial class FormGassRideLanjut: Form
    {
        public FormGassRideLanjut()
        {
            InitializeComponent();
        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void FormGassRideLanjut_Load(object sender, EventArgs e)
        {

        }

        private void buttonKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }



        private void buttonLanjut_Click(object sender, EventArgs e)
        {
            FormGassRideCari frm = new FormGassRideCari();
            frm.Owner = this;
            frm.ShowDialog();
            FormGassRideLanjut_Load(this, e);


        }

    }
}
