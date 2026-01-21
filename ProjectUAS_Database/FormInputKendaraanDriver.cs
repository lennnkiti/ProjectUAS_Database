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
    public partial class FormInputKendaraanDriver : Form
    {
        public FormInputKendaraanDriver(Driver userDriver)
        {
            InitializeComponent();
            driverBaru = userDriver;
        }
        public Driver driverBaru;
        private void buttonSignUp_Click(object sender, EventArgs e)
        {
            try
            {
                string idKendaraan = Kendaraan.GenerateIdKendaraan();

                // PERBAIKAN: Masukkan 'driverTerdaftar', bukan 'userSignUp'
                Kendaraan kendaraanBaru = new Kendaraan(idKendaraan, textBoxPlatNomor.Text, textBoxMerkKendaraan.Text, "Aktif", dateTimePickerTanggalProduksi.Value, driverBaru);

                // Simpan Kendaraan ke Database
                Kendaraan.TambahData(kendaraanBaru);

                MessageBox.Show("Registrasi Kendaraan Berhasil!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal: " + ex.Message);
            }
        }
    }
}
