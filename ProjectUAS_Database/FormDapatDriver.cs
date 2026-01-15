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
    public partial class FormDapatDriver: Form
    {
        private RequestOrder orderAktif;
        public FormDapatDriver(RequestOrder order)
        {
            InitializeComponent();
            orderAktif = order;
        }

        private void FormDapatDriver_Load(object sender, EventArgs e)
        {
            // === PANEL KIRI (ORDER) ===
            labelLokasiAwal.Text = orderAktif.LokasiAwal.NamaLokasi;
            labelLokasiAkhir.Text = orderAktif.LokasiAkhir.NamaLokasi;
            labelJarakKM.Text = orderAktif.JarakKM.ToString("0.00") + " KM";
            labelWaktuRequest.Text = orderAktif.WaktuOrder.ToString("dd-MM-yyyy HH:mm");
            labelTotalBayar.Text = "Rp " + orderAktif.TotalHarga.ToString("N0");
            labelStatusOrder.Text = orderAktif.StatusOrder;

            // === PANEL KANAN (DRIVER) ===
            labelGenderDriver.Text = orderAktif.Driver.NamaDriver.ToString();
            labelPlatNomor.Text = orderAktif.Driver.PlatNomorDriver;
            labelRatingDriver.Text = orderAktif.Driver.RatingDriver.ToString("0.0");
            labelGenderDriver.Text = orderAktif.Driver.JenisKelaminDriver;
            panelDriver.Visible = false;
        }
    }
}
