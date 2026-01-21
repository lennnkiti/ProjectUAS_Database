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
    public partial class FormDetailNotaPesanan : Form
    {
        NotaGasLivery nota;
        public FormDetailNotaPesanan(string nomorNota)
        {
            InitializeComponent();
            nota = new NotaGasLivery();
            nota.NomorNota = nomorNota;
        }

        private void dataGridViewDetailJual_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridViewDetailJual.Columns["btnDetailPesanan"].Index)
            {
                if (dataGridViewDetailJual.CurrentRow == null)
                {
                    MessageBox.Show("Pilih pesanan dulu");
                    return;
                }

                try
                {
                    MessageBox.Show("Pesanan berhasil diterima");
                    dataGridViewDetailJual.DataSource = nota.ListDetail;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void FormDetailNotaPesanan_Load(object sender, EventArgs e)
        {
            labelNoNotaText.Text = nota.NomorNota;
            labelTanggalText.Text = nota.WaktuSelesai.ToString("dd MMMM yyyy HH:mm:ss");
            labelTotalHargaText.Text = nota.TotalHarga.ToString("C2");
        }

        private void groupBoxNota_Enter(object sender, EventArgs e)
        {

        }
    }
}
