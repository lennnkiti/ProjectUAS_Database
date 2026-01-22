using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class TopUp
    {
        private string idTopUp;
        private User userTopUp;
        private double nominalMasuk;
        private DateTime tanggalTopUp;
        private string metodePembayaran;
        private double nominalKeluar;

        public TopUp(string idTopUp, User userTopUp, double nominalTopUp, DateTime tanggalTopUp, string metodePembayaran)
        {
            this.IdTopUp = idTopUp;
            this.UserTopUp = userTopUp;
            this.NominalMasuk = nominalTopUp;
            this.NominalKeluar = nominalTopUp;
            this.TanggalTopUp = tanggalTopUp;
            this.MetodePembayaran = metodePembayaran;
        }

        public TopUp()
        {
            this.idTopUp = ;
            this.userTopUp = userTopUp;
            this.nominalMasuk = nominalMasuk;
            this.tanggalTopUp = tanggalTopUp;
            this.metodePembayaran = metodePembayaran;
            this.nominalKeluar = nominalKeluar;
        }

        public string IdTopUp { get => idTopUp; set => idTopUp = value; }
        public User UserTopUp { get => userTopUp; set => userTopUp = value; }
        public DateTime TanggalTopUp { get => tanggalTopUp; set => tanggalTopUp = value; }
        public string MetodePembayaran { get => metodePembayaran; set => metodePembayaran = value; }
        public double NominalMasuk { get => nominalMasuk; set => nominalMasuk = value; }
        public double NominalKeluar { get => nominalKeluar; set => nominalKeluar = value; }

        public static void TambahTopUp(TopUp t)
        {
            // 1. simpan history
            string sql1 =
                "INSERT INTO thistoryTopUp(IdTopUp, IdUser, UangMasuk, WaktuTopUp, MetodeBayar) VALUES (" +
                "'" + t.IdTopUp + "', " +
                "'" + t.UserTopUp.UserID + "', " +
                t.NominalMasuk + ", " +
                "'" + t.TanggalTopUp.ToString("yyyy-MM-dd HH:mm:ss") + "', " +
                "'" + t.MetodePembayaran + "')";

            Koneksi.JalankanPerintahDML(sql1);
        }

        public static void TambahTransaksi(TopUp t)
        {
            // 2. simpan transaksi
            string sql2 = "INSERT INTO `mydb`.`thistorytopup` (IdTopUp, IdUser, UangKeluar, WaktuTopUp, MetodeBayar) " +
                $"VALUES ('{t.IdTopUp}', '{t.UserTopUp.UserID}', '{t.NominalKeluar}', '{t.TanggalTopUp.ToString("yyyy-MM-dd HH:mm:ss")}', '{t.MetodePembayaran}');";

            Koneksi.JalankanPerintahDML(sql2);
        }


        public void TopupSaldo(TopUp nominalTopup)
        {
            userTopUp.UpdateSaldoUser(NominalMasuk, userTopUp.UserID);
        }

        public static string GenerateIdTopUp()
        {
            string idBaru = "01";

            string perintah = "SELECT MAX(IdTopUp) FROM thistorytopup";
            MySqlDataReader drHasil = Koneksi.JalankanPerintahSelect(perintah);

            if (drHasil.Read() && drHasil[0] != DBNull.Value)
            {
                int lastNumber = int.Parse(drHasil.GetString(0));
                lastNumber++;
                idBaru = lastNumber.ToString("D2"); // 0001, 0002, dst
            }

            return idBaru;
        }

        public static List<TopUp> BacaData(string idUser)
        {
            List<TopUp> listRiwayat = new List<TopUp>();

            string perintah = "SELECT * FROM mydb.thistorytopup where IdUser = "+ idUser + ";";

            try
            {
                MySqlDataReader hasil = Koneksi.JalankanPerintahSelect(perintah);
                while (hasil.Read())
                {
                    TopUp riwayat = new TopUp();
                    riwayat.TanggalTopUp = DateTime.Parse(hasil.GetValue(4).ToString()); // Map Waktu to TanggalTopUp
                    riwayat.NominalMasuk = hasil.GetValue(2).ToString(); // Map UangMasuk to NominalTopUp
                    riwayat.NominalKeluar = hasil.GetDouble("UangKeluar");
                    listRiwayat.Add(riwayat);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Gagal mengambil riwayat transaksi: " + ex.Message);
            }

            return listRiwayat;
        }
    }
}
