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
        public FormDriverTerimaPesanan(User user)
        {
            InitializeComponent();
            driverLogin = user;
        }
        public User driverLogin;
        private void FormDriverTerimaPesanan_Load(object sender, EventArgs e)
        {
            dataGridViewPesanan.DataSource = RequestOrderView.BacaData();
            labelDriver.Text = driverLogin.Nama;

            if (dataGridViewPesanan.Columns.Count < 9)
            {
                //menambah button edit pada dgv:
                DataGridViewButtonColumn btnUbah = new DataGridViewButtonColumn();
                btnUbah.Text = "Terima"; //tulisan di button
                btnUbah.HeaderText = "Terima Pesanan"; //judul colom
                btnUbah.UseColumnTextForButtonValue = true; //agar muncul di button
                btnUbah.Name = "btnTerimaPesanan"; //nama objek button
                dataGridViewPesanan.Columns.Add(btnUbah); //tambah button ke grid
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewPesanan.Columns["btnTerimaPesanan"].Index)
            {
                if (dataGridViewPesanan.CurrentRow == null)
                {
                    MessageBox.Show("Pilih pesanan dulu");
                    return;
                }

                // 🔥 INI SUMBER IDUSER & WAKTUNYA
                string idRequest =
                    dataGridViewPesanan.CurrentRow.Cells["IdRequestOrder"].Value.ToString();

                try
                {
                    RequestOrderView.TerimaPesanan(idRequest, driverLogin.UserID);

                    MessageBox.Show("Pesanan berhasil diterima");
                    dataGridViewPesanan.DataSource = RequestOrderView.BacaData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            dataGridViewPesanan.DataSource = null;
            dataGridViewPesanan.DataSource = RequestOrderView.BacaData();

        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void labelDriver_Click(object sender, EventArgs e)
        {

        }
    }
}
