using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassPOS;

namespace ProjectUAS_Database
{
    public partial class FormGassRideLanjut: Form
    {
        User userLogin;
        public FormGassRideLanjut(User userLog)
        {
            InitializeComponent();
            userLogin = userLog;
        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        
        private void FormGassRideLanjut_Load(object sender, EventArgs e)
        {
            if (userLogin.Gender == "Wanita")
            {
                checkBoxWanita.Visible = true;
                checkBoxBukanWanita.Visible = true;
                labelDriverWanita.Visible = true;
                
            }
            else
            {
                checkBoxWanita.Visible = false;
                checkBoxBukanWanita.Visible = false;
                labelDriverWanita.Visible = false;
            }
            List<Lokasi> listLokasi = Lokasi.BacaData();
            
            comboBoxTitikJemput.DataSource = Lokasi.BacaData();
            comboBoxTitikJemput.DisplayMember = "NamaLokasi";
            comboBoxTitikJemput.ValueMember = "IdLokasi";

            comboBoxTitikTujuan.DataSource = Lokasi.BacaData();
            comboBoxTitikTujuan.DisplayMember = "NamaLokasi";
            comboBoxTitikTujuan.ValueMember = "IdLokasi";

            dateTimePickerJamJemput.MinDate = DateTime.Now;
            dateTimePickerJamJemput.MaxDate = DateTime.Now.AddHours(24);
        }

        private void buttonKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonLanjut_Click(object sender, EventArgs e)
        {
            RequestOrder requestOrder = new RequestOrder();

            requestOrder.IdRequestOrder = RequestOrder.GenerateIdRequestOrder();
            requestOrder.Pemesan = userLogin;
            requestOrder.JenisLayanan = "GasRide";
            requestOrder.LokasiAwal = (Lokasi)comboBoxTitikJemput.SelectedItem;
            requestOrder.LokasiAkhir = (Lokasi)comboBoxTitikTujuan.SelectedItem;
            requestOrder.WaktuOrder = dateTimePickerJamJemput.Value;
            requestOrder.IsRequestWanita = checkBoxWanita.Checked;
            requestOrder.IsRequestMotorBaru = checkBoxMotorBaru.Checked;

            FormGassLiveryCari frm = new FormGassLiveryCari(requestOrder, userLogin);
            frm.ShowDialog();
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dateTimePickerJamJemput_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
