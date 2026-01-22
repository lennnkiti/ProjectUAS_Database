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
            // Bersihkan datasource biar fresh
            dgvGassMon.DataSource = null;

            // Cek apakah user yang login ini adalah DRIVER?
            Driver driverSaya = Driver.AmbilDataDriver(userLogin.UserID);

            if (driverSaya != null)
            {
                // === JIKA DIA DRIVER: TAMPILKAN RIWAYAT PENARIKAN ===
                // Ubah judul form biar jelas (Opsional)
                this.Text = "History Penarikan Honor Driver";

                // Panggil method yang tadi kita buat di Class Driver
                List<RiwayatPenarikanDriver> listPenarikan = Driver.AmbilHistoryPenarikan(userLogin.UserID);

                dgvGassMon.DataSource = listPenarikan;

                // Rapikan Format Angka (Rupiah)
                if (dgvGassMon.Columns.Contains("Nominal"))
                {
                    dgvGassMon.Columns["Nominal"].DefaultCellStyle.Format = "N0";
                }
            }
            else
            {
                // === JIKA USER BIASA: TAMPILKAN RIWAYAT TOPUP/BELANJA ===
                this.Text = "History Transaksi User";

                List<TopUp> listTopUp = TopUp.BacaTopUp(userLogin.UserID);
                dgvGassMon.DataSource = listTopUp;

                // Sembunyikan kolom yang tidak perlu
                if (dgvGassMon.Columns.Contains("UserTopUp")) dgvGassMon.Columns["UserTopUp"].Visible = false;
                if (dgvGassMon.Columns.Contains("MetodePembayaran")) dgvGassMon.Columns["MetodePembayaran"].Visible = false;

                // Format Rupiah
                if (dgvGassMon.Columns.Contains("NominalMasuk")) dgvGassMon.Columns["NominalMasuk"].DefaultCellStyle.Format = "N0";
                if (dgvGassMon.Columns.Contains("NominalKeluar")) dgvGassMon.Columns["NominalKeluar"].DefaultCellStyle.Format = "N0";
            }

            // Bikin kolom memenuhi layar biar rapi
            dgvGassMon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void buttonKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
