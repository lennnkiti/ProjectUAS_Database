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
    public partial class FormKonfirmasiGassKan : Form
    {
        public FormKonfirmasiGassKan(Tenan t, User user)
        {
            InitializeComponent();
            tenanDipilih = t;
            userLogin = user;
        }
        public Tenan tenanDipilih;
        public User userLogin;
        public List<DetailPesanan> listPesanan = new List<DetailPesanan>();
        public RequestOrder request;
        private void FormKonfirmasiGassKan_Load(object sender, EventArgs e)
        {
            dgvMenu.DataSource = MenuMakanan.BacaData(tenanDipilih.IdTenan);
            labelNamaTenan.Text = tenanDipilih.NamaTenan;

            comboBoxTitikAntar.DataSource = Lokasi.BacaData("");
            comboBoxTitikAntar.DisplayMember = "NamaLokasi";
            comboBoxTitikAntar.ValueMember = "IdLokasi";

            dgvKeranjang.Columns["Tenan"].Visible = false;
            dgvKeranjang.Columns["IdTenan"].Visible = false;


            dateTimePickerJamJemput.MinDate = DateTime.Now;
            dateTimePickerJamJemput.MaxDate = DateTime.Now.AddHours(24);
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow == null)
            {
                MessageBox.Show("Pilih menu dulu!");
                return;
            }

            DetailPesanan d = new DetailPesanan();
            d.KodeMenu = dgvMenu.CurrentRow.Cells["IdMenu"].Value.ToString();
            d.NamaMenu = dgvMenu.CurrentRow.Cells["NamaMenu"].Value.ToString();
            d.HargaMenu = double.Parse(dgvMenu.CurrentRow.Cells["HargaMenu"].Value.ToString());
            d.JumlahPesan = (int)numericUpDownJumlah.Value;

            listPesanan.Add(d);

            dgvKeranjang.DataSource = null;
            dgvKeranjang.DataSource = listPesanan;
        }

        private void buttonCheckout_Click(object sender, EventArgs e)
        {
            if (listPesanan.Count == 0)
            {
                MessageBox.Show("Pesanan masih kosong!");
                return;
            }

            // 1. Hitung total
            double total = 0;
            foreach (DetailPesanan p in listPesanan)
                total += p.Subtotal;

            // 2. Generate ID
            request = new RequestOrder();

            request.IdRequestOrder = RequestOrder.GenerateIdRequestOrder();
            request.Pemesan = userLogin;
            request.JenisLayanan = "GasKan";
            request.LokasiAwal = tenanDipilih.LokasiTenan;
            request.Tenan = tenanDipilih;

            request.LokasiAkhir = (Lokasi)comboBoxTitikAntar.SelectedItem;
            request.WaktuOrder = dateTimePickerJamJemput.Value;

            // 3. Hitung ongkir
            double jarak = RequestOrder.HitungJarak(
                request.LokasiAwal,
                request.LokasiAkhir
            );

            double ongkir = RequestOrder.HitungHargaJarakGassKan(
                jarak,
                request.WaktuOrder
            );

            request.JarakKM = Math.Round(jarak, 2);
            request.TotalHarga = total + ongkir;

            FormGassLiveryCari frm = new FormGassLiveryCari(request, userLogin, listPesanan);
            frm.ShowDialog();
            this.Hide();
        }

        private void buttonKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvMenu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
    }
}
