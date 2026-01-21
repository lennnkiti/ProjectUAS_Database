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
    public partial class FormInputDataTenan : Form
    {
        public FormInputDataTenan()
        {
            InitializeComponent();
        }

        private void buttonSignUp_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. BUAT OBJEK DRIVER (Menghubungkan ke User yang dikirim dari Form sebelumnya)
                string kodeTenan = Tenan.GenerateIdTenan();

                // FIX CS1503: Gunakan 'userSignUp' (objek), bukan 'idUser' (string)
                // Parameter: (kode, objekUser, rating, saldo)
                Tenan tenanBaru = new Tenan(kodeTenan, textBoxNamaTenan.Text, 0, textBoxAlamatTenan.Text, double.Parse(textBoxLatitude.Text), double.Parse(textBoxLongitude.Text));

                // 2. SIMPAN DRIVER KE DATABASE (Wajib ini dulu sebelum kendaraan!)
                Tenan.TambahData(tenanBaru);

                this.Close(); // Baru close setelah urusan kendaraan selesai
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal: " + ex.Message);
            }
        }
    }
}
