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
    public partial class FormNotaUser : Form
    {
        public FormNotaUser(NotaGasLivery nota)
        {
            InitializeComponent();
            notaGasLivery = nota;
        }
        public User userLogin;
        public NotaGasLivery notaGasLivery;
        private void FormNotaUser_Load(object sender, EventArgs e)
        {
            labelNomorNota.Text = notaGasLivery.NomorNota;
            labelTanggal.Text = notaGasLivery.WaktuSelesai.ToString("dd MMMM yyyy");
            labelMethodPembayaran.Text = notaGasLivery.MetodePembayaran;
            labelTotalHarga.Text = "Rp " + notaGasLivery.TotalHarga.ToString("N0");

            if (notaGasLivery.Request.IsRequestWanita == true)
            {
                labelBiayaPermintaanDW.Visible = true;
                labelNilaiDW.Visible = true;
            }
            else
            {
                labelBiayaPermintaanDW.Visible = false;
                labelNilaiDW.Visible = false;
            }

            if (notaGasLivery.Request.IsRequestMotorBaru == true)
            {
                labelPermintaanMB.Visible = true;
                labelNilaiMB.Visible = true;
            }
            else
            {
                labelPermintaanMB.Visible = false;
                labelNilaiMB.Visible = false;
            }
        }

        private void btnLihatDetail_Click(object sender, EventArgs e)
        {
            FormDetailNotaPesanan frm = new FormDetailNotaPesanan(userLogin.UserID);
            frm.Owner = this;
            frm.ShowDialog();
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
