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
    public partial class FormTarikHonorDriver : Form
    {
        User userLogin;
        Driver driverSaya;

        public FormTarikHonorDriver(User u)
        {
            InitializeComponent();
            userLogin = u;
        }

        private void FormTarikHonorDriver_Load(object sender, EventArgs e)
        {
            driverSaya = Driver.AmbilDataDriver(userLogin.UserID);

            if (driverSaya == null)
            {
                MessageBox.Show("Anda bukan driver!");
                this.Close();
            }
            else
            {
                labelNamaDriver.Text = driverSaya.UserDriver.NamaUser;
                labelSaldoDriver.Text = "Rp " + driverSaya.SaldoDriver.ToString("N0");
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonTarik_Click(object sender, EventArgs e)
        {
            try
            {
                // --- VALIDASI 1: HARI (SABTU / MINGGU) ---
                DateTime tglPilihan = dateTimePickerTarik.Value;

                if (tglPilihan.DayOfWeek != DayOfWeek.Saturday && tglPilihan.DayOfWeek != DayOfWeek.Sunday)
                {
                    MessageBox.Show("Pencairan dana hanya dapat dilakukan pada hari Sabtu atau Minggu.", "Gagal");
                    return;
                }

                // --- VALIDASI 2: NOMINAL ---
                if (string.IsNullOrWhiteSpace(numericUpDownNominalTarik.Value.ToString())) return;

                double nominalTarik = double.Parse(numericUpDownNominalTarik.Value.ToString());

                // Cek Saldo Cukup
                if (nominalTarik > driverSaya.SaldoDriver)
                {
                    MessageBox.Show("Saldo Driver tidak mencukupi!", "Gagal");
                    return;
                }

                // Cek Kelipatan 10.000
                if (nominalTarik % 10000 != 0)
                {
                    MessageBox.Show("Penarikan harus kelipatan Rp 10.000.", "Gagal");
                    return;
                }

                if (nominalTarik <= 0)
                {
                    MessageBox.Show("Nominal tidak valid.", "Gagal");
                    return;
                }

                // --- EKSEKUSI PENCAIRAN ---

                // 1. Kurangi Saldo di Sistem Driver (tdriver)
                Driver.TarikSaldoSistem(driverSaya.KodeDriver, nominalTarik);

                // 2. Tambah Saldo ke Dompet Utama User (tuser)
                userLogin.UpdateSaldoUser(nominalTarik, userLogin.UserID);

                // 3. Simpan History Penarikan
                DateTime waktuSekarang = DateTime.Now;
                TopUp mutasiMasuk = new TopUp();
                mutasiMasuk.IdTopUp = TopUp.GenerateIdTopUp();
                mutasiMasuk.UserTopUp = userLogin;
                mutasiMasuk.NominalMasuk = nominalTarik; // <--- UANG MASUK
                mutasiMasuk.NominalKeluar = 0;
                mutasiMasuk.TanggalTopUp = waktuSekarang;
                mutasiMasuk.MetodePembayaran = "Honor Driver"; // Keterangan sumber dana

                TopUp.TambahTopUp(mutasiMasuk); // Panggil method yg udh ada di Class TopUp
                Driver.SimpanHistoryPenarikan(Driver.GenerateIdPenarikan(), waktuSekarang, nominalTarik, driverSaya.KodeDriver);


                MessageBox.Show("Berhasil! Dana Rp " + nominalTarik.ToString("N0") + " telah masuk ke Saldo Utama Anda.");

                // Refresh Tampilan Saldo
                FormTarikHonorDriver_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
