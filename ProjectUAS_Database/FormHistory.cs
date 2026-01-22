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
    public partial class FormHistory : Form
    {
        public FormHistory(User user)
        {
            InitializeComponent();
            userLogin = user;
        }
        public User userLogin;
        public NotaGasLivery notaGasLivery;

        private void FormHistory_Load(object sender, EventArgs e)
        {
            string idUser = userLogin.UserID;
            dgvDataHistory.DataSource = NotaGasLiveryView.BacaData(idUser);
            
            if (dgvDataHistory.Columns.Count < 7)
            {
                //menambah button edit pada dgv:
                DataGridViewButtonColumn btnNota = new DataGridViewButtonColumn();
                btnNota.Text = "Nota"; //tulisan di button
                btnNota.HeaderText = "Nota Pesanan"; //judul colom
                btnNota.UseColumnTextForButtonValue = true; //agar muncul di button
                btnNota.Name = "btnNotaPesanan"; //nama objek button
                dgvDataHistory.Columns.Add(btnNota); //tambah button ke grid
            }
        }

        private void dgvDataHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvDataHistory.Columns["btnNotaPesanan"].Index)
            {
                // 1. Ambil Nomor Nota dari baris yang diklik (Kolom 0)
                string idNota = dgvDataHistory.Rows[e.RowIndex].Cells[0].Value.ToString();

                // 2. Buat objek FormNotaUser
                FormNotaUser frm = new FormNotaUser();

                // 3. ISI VARIABELNYA (Ini langkah yang tadi kamu lewati!)
                frm.notaDipilih = idNota;

                frm.Owner = this;
                frm.ShowDialog();

                // Refresh grid setelah tutup nota
                FormHistory_Load(this, e);
            }
        }

        private void buttonBatal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
