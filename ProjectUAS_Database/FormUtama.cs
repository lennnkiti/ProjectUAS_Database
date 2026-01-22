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
using System.Configuration;

namespace ProjectUAS_Database
{
    public partial class FormUtama: Form
    {
        
        public FormUtama()
        {
            InitializeComponent();
        }
        public User userLogin;
        public RequestOrder request;
        public List<DetailNotaGasKan> listKeranjang;

        private void buttonGassKan_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormGassKan"];
            if (form == null)
            {
                FormGassKan frmGassKan = new FormGassKan(userLogin);
                frmGassKan.MdiParent = this.MdiParent;
                frmGassKan.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void buttonGassSend_Click(object sender, EventArgs e)
        {
            
        }

        private void buttonGassRide_Click(object sender, EventArgs e)
        {
            if (userLogin.KodeStatus.IdStatus == "01")
            {
                Form form = Application.OpenForms["FormGassRideLanjut"];
                if (form == null)
                {
                    FormGassRideLanjut frmGassRide = new FormGassRideLanjut(userLogin);
                    frmGassRide.MdiParent = this.MdiParent;
                    frmGassRide.Show();
                }
                else
                {
                    form.Show();
                    form.BringToFront();
                }
            }
            else if (userLogin.KodeStatus.IdStatus == "02")
            {
                Form form = Application.OpenForms["FormDriverTerimaPesanan"];
                if (form == null)
                {
                    FormDriverTerimaPesanan frmGassRide = new FormDriverTerimaPesanan(userLogin);
                    frmGassRide.MdiParent = this.MdiParent;
                    frmGassRide.Show();
                }
                else
                {
                    form.Show();
                    form.BringToFront();
                }
            }
            else if (userLogin.KodeStatus.IdStatus == "04")
            {
                Form form = Application.OpenForms["FormAdmin"];
                if (form == null)
                {
                    FormAdmin frmGassRide = new FormAdmin(userLogin);
                    frmGassRide.MdiParent = this.MdiParent;
                    frmGassRide.Show();
                }
                else
                {
                    form.Show();
                    form.BringToFront();
                }
            }
        }

        private void FormUtama_Load(object sender, EventArgs e)
        {
            this.Hide();
            FormLogin frmLogin = new FormLogin();
            frmLogin.Owner = this;
            frmLogin.ShowDialog();
            if (userLogin == null)
            {
                this.Close();
            }
            else
            {
                this.Show();
                labelNama.Text = userLogin.Nama + "!";
                MessageBox.Show("Selamat datang " + userLogin.UserID);
                RefreshSaldoPoin();
            }
        }

        private void buttonGassMon_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormGassMon"];
            if (form == null)
            {
                FormGassMon frmTopUp = new FormGassMon(userLogin);
                frmTopUp.MdiParent = this.MdiParent;
                frmTopUp.ShowDialog();
                RefreshSaldoPoin();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void buttonTopUp_Click(object sender, EventArgs e)
        {
            if (userLogin.KodeStatus.IdStatus == "01")
            {
                Form form = Application.OpenForms["FormTopUp"];
                if (form == null)
                {
                    FormTopUp frmTopUp = new FormTopUp(userLogin);
                    frmTopUp.MdiParent = this.MdiParent;
                    frmTopUp.ShowDialog();
                    RefreshSaldoPoin();
                }
                else
                {
                    form.Show();
                    form.BringToFront();
                }
            }
            else if (userLogin.KodeStatus.IdStatus == "02")
            {
                Form form = Application.OpenForms["FormTarikHonorDriver"];
                if (form == null)
                {
                    FormTarikHonorDriver frmGassRide = new FormTarikHonorDriver(userLogin);
                    frmGassRide.MdiParent = this.MdiParent;
                    frmGassRide.ShowDialog();
                    RefreshSaldoPoin();
                }
                else
                {
                    form.Show();
                    form.BringToFront();
                }
            }
        }

        public void RefreshSaldoPoin()
        {
            labelSaldo.Text = userLogin.Saldo.ToString();
            labelPoin.Text = userLogin.Poin.ToString();
        }

        private void labelHi_Click(object sender, EventArgs e)
        {

        }

        private void buttonDapatDriver_Click(object sender, EventArgs e)
        {
            request = RequestOrder.AmbilPesananDiterima(userLogin.UserID);
            if (this.request == null)
            {
                MessageBox.Show("Belum ada driver yang mengambil pesanan Anda, atau pesanan tidak ditemukan.");
                return; // STOP DISINI biar gak lanjut ke bawah (dan gak error)
            }

            Form form = Application.OpenForms["FormDapatDriver"];
            if (form == null)
            {
                if (request.JenisLayanan == "GasKan")
                {
                    // listBelanjaanSaya adalah variable list di Form Utama
                    FormDapatDriver frm = new FormDapatDriver(userLogin, request, listKeranjang);
                    frm.Show();
                }
                // Kalau Transaksi GasRide (Gak ada belanjaan)
                else
                {
                    FormDapatDriver frm = new FormDapatDriver(userLogin, request, null);
                    frm.Show();
                }
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form form = Application.OpenForms["FormHistory"];
            if (form == null)
            {
                FormHistory frmDptDriver = new FormHistory(userLogin);
                frmDptDriver.MdiParent = this.MdiParent;
                frmDptDriver.Show();
            }
            else
            {
                form.Show();
                form.BringToFront();
            }
        }
    }
}
