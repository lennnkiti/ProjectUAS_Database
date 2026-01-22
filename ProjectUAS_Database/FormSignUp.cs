using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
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
            try
            {
                if (radioButtonUser.Checked == true)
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
                        MessageBox.Show("Registrasi berhasil! Silakan Mengisi Data Driver");

                        string kodeDriver = Driver.GenerateKode();
                        Driver driverBaru = new Driver();
                        driverBaru.KodeDriver = kodeDriver;
                        driverBaru.UserDriver = userSignUp;
                        driverBaru.StatusDriver = "1"; // Status aktif saat daftar
                        driverBaru.RatingDriver = 0;
                        driverBaru.SaldoDriver = 0;
                        Driver.TambahData(driverBaru); // Simpan driver dulu ke DB

                        FormInputKendaraanDriver formInputKendaraanDriver = new FormInputKendaraanDriver(driverBaru);
                        formInputKendaraanDriver.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Password dan Re-Enter Password tidak sesuai.");
                    }
                }
            }
           catch (Exception ex)
            {
                MessageBox.Show("Terjadi kesalahan: " + ex.Message);
            }

        }

        private void FormSignUp_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void labelHeader_Click(object sender, EventArgs e)
        {

        }

        private void textBoxAlamat_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelPassword_Click(object sender, EventArgs e)
        {

        }

        private void textBoxNama_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelUserName_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxNomorTelepon_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxReEnterPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePickerTanggalLahir_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxGender_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void radioButtonUser_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButtonDriver_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButtonTenan_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
    }
}
