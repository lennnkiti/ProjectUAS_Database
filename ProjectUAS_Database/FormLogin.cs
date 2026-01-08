using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassPOS;

namespace ProjectUAS_Database
{
    public partial class FormLogin: Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        
        private void Form1_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void textBoxUserName_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelUserName_Click(object sender, EventArgs e)
        {

        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text;
            string password = textBoxPassword.Text;

            FormUtama frmUtama = (FormUtama)this.Owner;

            frmUtama.userLogin = User.BacaLogin(username, password);
            
            if (frmUtama.userLogin is null)
            {
                MessageBox.Show("Username atau Password salah.", "Kesalahan");
                this.Close();
            }
            else
            {
                this.Close();
                MessageBox.Show(
        "IdStatus = [" + frmUtama.userLogin.KodeStatus.IdStatus + "]",
        "DEBUG"
    );
            }

        }

        private void textBoxUserName_Click(object sender, EventArgs e)
        {
            
        }

        private void textBoxPassword_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void buttonSignUp_Click(object sender, EventArgs e)
        {
            
        }

        private void labelSignUp_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormSignUp"];
            if (form == null)
            {
                FormSignUp frmSignUp = new FormSignUp();
                frmSignUp.MdiParent = this.MdiParent;
                frmSignUp.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }
    }
}
