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
    public partial class FormGassKan: Form
    {
        public User userLogin;
        public FormGassKan(User user)
        {
            InitializeComponent();
            this.userLogin = user;
        }
        public Tenan tenan;
        private void buttonKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormGassKan_Load(object sender, EventArgs e)
        {
            List<Tenan> listTenan = Tenan.BacaData("","");
            dataGridViewTenan.DataSource = listTenan;



            if (dataGridViewTenan.Columns.Count < 7)
            {
                //menambah button edit pada dgv:
                DataGridViewButtonColumn btnPesan = new DataGridViewButtonColumn();
                btnPesan.Text = "Pesan"; //tulisan di button
                btnPesan.HeaderText = "Terima Pesanan"; //judul colom
                btnPesan.UseColumnTextForButtonValue = true; //agar muncul di button
                btnPesan.Name = "btnPesan"; //nama objek button
                dataGridViewTenan.Columns.Add(btnPesan); //tambah button ke grid

            }
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {

        }

        private void dataGridViewTenan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewTenan.Columns["btnPesan"].Index)
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == dataGridViewTenan.Columns["btnPesan"].Index)
                {
                    // Ambil object Tenan utuh dari DataBoundItem
                    Tenan t = (Tenan)dataGridViewTenan.Rows[e.RowIndex].DataBoundItem;

                    // Pindah ke Form Menu
                    FormKonfirmasiGassKan frm = new FormKonfirmasiGassKan(t, userLogin);
                    frm.Show();
                    this.Hide();
                }
            }
        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            string kolom, nilai;

            // kolom yang mau dicari
            kolom = "NamaTenan";
            nilai = txtCari.Text;

            // eksekusi SELECT dengan LIKE
            List<Tenan> listHasil = Tenan.BacaData(kolom, nilai);

            // tampilkan ke DataGridView
            dataGridViewTenan.DataSource = listHasil;
        }
    }
}
