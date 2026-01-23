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


            dateTimePickerJamJemput.MinDate = DateTime.Now;
            dateTimePickerJamJemput.MaxDate = DateTime.Now.AddHours(24);
        }

        private void buttonTambah_Click(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow != null)
            {
                // 1. Ambil data dari baris yang dipilih di dgvMenu
                string kode = dgvMenu.CurrentRow.Cells["IdMenu"].Value.ToString();
                string nama = dgvMenu.CurrentRow.Cells["NamaMenu"].Value.ToString();
                double harga = double.Parse(dgvMenu.CurrentRow.Cells["HargaMenu"].Value.ToString());
                int jumlah = (int)numericUpDownJumlah.Value;

                // 2. Panggil method di class DetailPesanan (Sesuai aturan No. 1)
                DetailPesanan.TambahPesanan(this.listPesanan, kode, nama, harga, jumlah);

                // 3. Refresh DataGridView Keranjang
                dgvKeranjang.DataSource = null;
                dgvKeranjang.DataSource = this.listPesanan;

                // Reset numericUpDown ke 1 setelah menambah
                numericUpDownJumlah.Value = 1;
            }
            else
            {
                MessageBox.Show("Pilih menu terlebih dahulu dari daftar menu!");
            }
        }

        private void buttonCheckout_Click(object sender, EventArgs e)
        {
            if (listPesanan.Count > 0)
            {
                // 1. Buat object request
                request = new RequestOrder();
                request.IdRequestOrder = RequestOrder.GenerateIdRequestOrder();
                request.Pemesan = userLogin;
                request.JenisLayanan = "GasKan";
                request.Tenan = tenanDipilih;
                request.LokasiAwal = tenanDipilih.LokasiTenan;
                request.LokasiAkhir = (Lokasi)comboBoxTitikAntar.SelectedItem;
                request.WaktuOrder = dateTimePickerJamJemput.Value;
                request.StatusOrder = "Menunggu";
                

                // 2. Hitung total makanan menggunakan method di class
                double totalMakanan = DetailPesanan.HitungTotalSubtotal(listPesanan);

                // 3. Panggil method hitung harga di class RequestOrder (Sesuai perbaikan sebelumnya)
                request.HitungTotalHargaGassKan(totalMakanan);

                // 4. Lanjut ke form pencarian driver
                FormGassLiveryCari frm = new FormGassLiveryCari(request, userLogin, listPesanan);
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Keranjang belanja Anda masih kosong!");
            }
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
