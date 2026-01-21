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
    public partial class FormSignUp: Form
    {
        public FormSignUp()
        {
            InitializeComponent();
        }

        private void buttonSignUp_Click(object sender, EventArgs e)
        {
             if(radioButtonUser.Checked == true)
            {
                if (textBoxPassword.Text == textBoxReEnterPassword.Text)
                {
                    string idUser = User.GenerateIdUser();

                    Status statusUser = new Status();
                    statusUser.IdStatus = "01";

                    User userSignUp = new User(
                    idUser,
                    textBoxNama.Text,
                    dateTimePickerTanggalLahir.Value,
                    textBoxAlamat.Text,
                    textBoxEmail.Text,
                    comboBoxGender.SelectedItem.ToString(),
                    textBoxNomorTelepon.Text,
                    textBoxUsername.Text,
                    textBoxPassword.Text,
                    statusUser);

                    User.TambahData(userSignUp);

                    MessageBox.Show("Registrasi berhasil! Silakan login.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Password dan Re-Enter Password tidak sesuai.");
                }
            }
            else if (radioButtonDriver.Checked == true)
            {
                if (textBoxPassword.Text == textBoxReEnterPassword.Text)
                {
                    string idUser = User.GenerateIdUser();

                    Status statusUser = new Status();
                    statusUser.IdStatus = "02";

                    User userSignUp = new User(
                    idUser,
                    textBoxNama.Text,
                    dateTimePickerTanggalLahir.Value,
                    textBoxAlamat.Text,
                    textBoxEmail.Text,
                    comboBoxGender.SelectedItem.ToString(),
                    textBoxNomorTelepon.Text,
                    textBoxUsername.Text,
                    textBoxPassword.Text,
                    statusUser);

                    User.TambahData(userSignUp);

                    MessageBox.Show("Registrasi berhasil! Silakan login.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Password dan Re-Enter Password tidak sesuai.");
                }
            }
            else if (radioButtonTenan.Checked == true)
            {
                if (textBoxPassword.Text == textBoxReEnterPassword.Text)
                {
                    string idUser = User.GenerateIdUser();

                    Status statusUser = new Status();
                    statusUser.IdStatus = "03";

                    User userSignUp = new User(
                    idUser,
                    textBoxNama.Text,
                    dateTimePickerTanggalLahir.Value,
                    textBoxAlamat.Text,
                    textBoxEmail.Text,
                    comboBoxGender.SelectedItem.ToString(),
                    textBoxNomorTelepon.Text,
                    textBoxUsername.Text,
                    textBoxPassword.Text,
                    statusUser);

                    User.TambahData(userSignUp);

                    MessageBox.Show("Registrasi berhasil! Silakan login.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Password dan Re-Enter Password tidak sesuai.");
                }
            }

        }

        private void FormSignUp_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }
}
