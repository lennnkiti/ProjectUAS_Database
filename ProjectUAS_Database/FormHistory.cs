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
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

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
            if (e.ColumnIndex == dgvDataHistory.Columns["btnNotaPesanan"].Index)
            {
                FormNotaUser frm = new FormNotaUser(notaGasLivery);
                frm.Owner = this;
                frm.ShowDialog();
                FormHistory_Load(this, e); //refresh datagrid
            }
        }

        private void btnDetailPesanan_Click(object sender, EventArgs e)
        {
            
        }

        private void buttonBatal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
