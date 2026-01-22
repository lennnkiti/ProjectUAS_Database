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
                labelNamaDriver.Text = driverSaya.UserDriver.Nama;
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
                // --- VALIDASI 1: HARI (SABTU / MINGGU) --- SHRUSNYA DATETIME.NOW, CUMA KARENA DEMO MAKA AMBIL VALUE
                DateTime tglPilihan = dateTimePickerTarik.Value;

                if (tglPilihan.DayOfWeek != DayOfWeek.Saturday && tglPilihan.DayOfWeek != DayOfWeek.Sunday)
                {
                    MessageBox.Show("Pencairan dana hanya dapat dilakukan pada hari Sabtu atau Minggu.", "Gagal");
                    return;
                }

                // --- VALIDASI 2: NOMINAL ---
                if (numericUpDownNominalTarik.Value <= 0) return;

                double nominalTarik = (double)numericUpDownNominalTarik.Value;

                // Cek Saldo Cukup
                if (nominalTarik > driverSaya.SaldoDriver)
                {
                    MessageBox.Show("Saldo honor Anda tidak mencukupi!", "Gagal");
                    return;
                }

                // Cek Kelipatan 10.000 sesuai aturan
                if (nominalTarik % 10000 != 0)
                {
                    MessageBox.Show("Penarikan honor harus dalam kelipatan Rp 10.000.", "Gagal");
                    return;
                }

                // --- EKSEKUSI PENARIKAN ---
                // 1. Kurangi Saldo di tdriver
                Driver.TarikSaldoSistem(driverSaya.KodeDriver, nominalTarik);

                // 2. Tambah Saldo ke Dompet Utama di tuser
                userLogin.UpdateSaldoUser(nominalTarik, userLogin.UserID);

                // 3. Simpan Riwayat Penarikan
                string idPenarikan = Driver.GenerateIdPenarikan();
                Driver.SimpanHistoryPenarikan(idPenarikan, tglPilihan, nominalTarik, driverSaya.KodeDriver);

                // 4. Catat mutasi masuk ke Saldo Utama (Gass-Mon) agar transparan di rekap user
                TopUp mutasi = new TopUp();
                mutasi.IdTopUp = TopUp.GenerateIdTopUp();
                mutasi.UserTopUp = userLogin;
                mutasi.NominalMasuk = nominalTarik;
                mutasi.NominalKeluar = 0;
                mutasi.TanggalTopUp = tglPilihan;
                mutasi.MetodePembayaran = "Tarik Honor";
                TopUp.TambahTopUp(mutasi);

                MessageBox.Show("Berhasil! Honor sebesar Rp " + nominalTarik.ToString("N0") + " telah dipindahkan ke Saldo Utama Anda.");

                // Refresh Data
                FormTarikHonorDriver_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
