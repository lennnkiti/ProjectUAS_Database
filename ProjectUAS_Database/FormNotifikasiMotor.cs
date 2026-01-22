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
    public partial class FormNotifikasiMotor : Form
    {
        public FormNotifikasiMotor()
        {
            InitializeComponent();
        }

        private void FormNotifikasiMotor_Load(object sender, EventArgs e)
        {
            List<Kendaraan> listMotor = Kendaraan.BacaDataAuditMotor();

            // 2. Bind ke DataGridView
            dgvDataMotor.DataSource = null;
            dgvDataMotor.DataSource = listMotor;

            // 3. Atur kolom button jika belum ada
            if (dgvDataMotor.Columns["btnAksi"] == null)
            {
                DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
                btnCol.HeaderText = "Tindakan Admin";
                btnCol.Text = "Aksi";
                btnCol.Name = "btnAksi";
                // Matikan UseColumnTextForButtonValue agar teks bisa berbeda tiap baris
                btnCol.UseColumnTextForButtonValue = false;
                dgvDataMotor.Columns.Add(btnCol);
            }
        }

        private void buttonBatal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDataMotor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Cek jika yang diklik adalah kolom button
            if (dgvDataMotor.Columns[e.ColumnIndex].Name == "btnAksi")
            {
                // Ambil data kendaraan dari baris yang diklik
                Kendaraan k = (Kendaraan)dgvDataMotor.Rows[e.RowIndex].DataBoundItem;

                if (k.ActionText == "Nonaktifkan")
                {
                    DialogResult konfirmasi = MessageBox.Show("Nonaktifkan kendaraan " + k.PlatNomor + "?", "Konfirmasi", MessageBoxButtons.YesNo);
                    if (konfirmasi == DialogResult.Yes)
                    {
                        // Panggil method class untuk eksekusi
                        Kendaraan.JalankanNonaktif(k.IdKendaraan, k.ActionText);
                        MessageBox.Show("Kendaraan telah dinonaktifkan.");
                    }
                }
                else if (k.ActionText == "Reminder")
                {
                    MessageBox.Show("Reminder terkirim ke driver: " + k.DriverKendaraan.UserDriver.Nama);
                }
            }
        }
    }
}
