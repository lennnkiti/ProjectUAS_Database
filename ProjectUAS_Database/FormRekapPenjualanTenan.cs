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
    public partial class FormRekapPenjualanTenan : Form
    {
        public User userTenan;
        public FormRekapPenjualanTenan(User user)
        {
            InitializeComponent();
            userTenan = user;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void buttonBatal_Click(object sender, EventArgs e)
        {

        }

        private void dgvDataHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormRekapPenjualanTenan_Load(object sender, EventArgs e)
        {
            dateTimePickerAwal.Value = DateTime.Now;
            dateTimePickerAkhir.Value = DateTime.Now;
        }

        private void buttonTampilkan_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Dapatkan KodeTenan (asumsi method mapping ada di class)
                string kodeTenanLogin = RekapPenjualanTenan.AmbilKodeTenan(userTenan.UserID);

                if (kodeTenanLogin != "")
                {
                    // 2. Ambil data rekap (Tanpa keyword 'var')
                    List<RekapPenjualanTenan> listData = RekapPenjualanTenan.BacaRekap(
                        kodeTenanLogin,
                        dateTimePickerAwal.Value,
                        dateTimePickerAkhir.Value
                    );

                    // 3. Tampilkan ke DataGridView
                    dgvDataRekapPenjualan.DataSource = null;
                    dgvDataRekapPenjualan.DataSource = listData;

                    double total = 0;
                    foreach (RekapPenjualanTenan item in listData)
                    {
                        total += item.TotalOmzet;
                    }
                    labelTotalPendapatan.Text = "Total Omzet: Rp " + total.ToString("N0");
                }
                else
                {
                    MessageBox.Show("Data Tenan tidak ditemukan untuk user ini.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengambil laporan: " + ex.Message);
            }
        }
    }
}
