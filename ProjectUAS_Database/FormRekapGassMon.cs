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
    public partial class FormRekapGassMon : Form
    {
        User userLogin;

        public FormRekapGassMon(User user)
        {
            InitializeComponent();
            userLogin = user;
        }

        private void FormRekapGassMon_Load(object sender, EventArgs e)
        {
            try
            {
                List<RiwayatGassMon> listRiwayat = RiwayatGassMon.BacaData(userLogin.UserID);
                dgvRekap.DataSource = listRiwayat;

                if (dgvRekap.ColumnCount > 0)
                {
                    dgvRekap.Columns["Waktu"].DefaultCellStyle.Format = "dd MMM yyyy HH:mm:ss";
                    dgvRekap.Columns["NominalMasuk"].DefaultCellStyle.Format = "N0";
                    dgvRekap.Columns["NominalKeluar"].DefaultCellStyle.Format = "N0";
                    
                    dgvRekap.Columns["Waktu"].Width = 150;
                    dgvRekap.Columns["JenisTransaksi"].HeaderText = "Jenis Transaksi";
                    dgvRekap.Columns["NominalMasuk"].HeaderText = "Uang Masuk";
                    dgvRekap.Columns["NominalKeluar"].HeaderText = "Uang Keluar";
                    
                    dgvRekap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message);
            }
        }
    }
}
