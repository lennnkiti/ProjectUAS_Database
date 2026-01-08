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
            //// ambil lokasi yg diinput user
            //Lokasi lokasiAwal = (Lokasi)comboBoxTitikJemput.SelectedItem;
            //Lokasi lokasiTujuan = (Lokasi)comboBoxTitikTujuan.SelectedItem;

            //if (lokasiAwal.IdLokasi == lokasiTujuan.IdLokasi)
            //{
            //    MessageBox.Show("Lokasi asal dan tujuan tidak boleh sama!");
            //    return;
            //}

            //RequestOrder requestOrder = new RequestOrder();
            //requestOrder.IdRequestOrder = RequestOrder.GenerateIdRequestOrder();
            //requestOrder.LokasiAwal = lokasiAwal;
            //requestOrder.LokasiAkhir = lokasiTujuan;
            //requestOrder.WaktuOrder = dateTimePickerJamJemput.Value;
            //requestOrder.JenisLayanan = "GasRide";

            //requestOrder.IsRequestWanita = checkBoxWanita.Checked;
            //requestOrder.IsRequestMotorBaru = checkBoxMotorBaru.Checked;
            //requestOrder.Pemesan = FormUtama.userLogin;

            //FormGassRideCari frm = new FormGassRideCari();
            //frm.ShowDialog();

            RequestOrder requestOrder = new RequestOrder();

            requestOrder.IdRequestOrder = RequestOrder.GenerateIdRequestOrder();
            requestOrder.Pemesan = userLogin;
            requestOrder.JenisLayanan = "GasRide";
            requestOrder.LokasiAwal = (Lokasi)comboBoxTitikJemput.SelectedItem;
            requestOrder.LokasiAkhir = (Lokasi)comboBoxTitikTujuan.SelectedItem;
            requestOrder.WaktuOrder = dateTimePickerJamJemput.Value;
            requestOrder.IsRequestWanita = checkBoxWanita.Checked;
            requestOrder.IsRequestMotorBaru = checkBoxMotorBaru.Checked;
            requestOrder.StatusOrder = "Menunggu";

            FormGassRideCari frm = new FormGassRideCari(requestOrder);
            frm.ShowDialog();
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
