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
        private double nominalTopUp;
        private DateTime tanggalTopUp;
        private string metodePembayaran;

        public TopUp(string idTopUp, User userTopUp, double nominalTopUp, DateTime tanggalTopUp, string metodePembayaran)
        {
            this.IdTopUp = idTopUp;
            this.UserTopUp = userTopUp;
            this.NominalTopUp = nominalTopUp;
            this.TanggalTopUp = tanggalTopUp;
            this.MetodePembayaran = metodePembayaran;
        }

        public string IdTopUp { get => idTopUp; set => idTopUp = value; }
        public User UserTopUp { get => userTopUp; set => userTopUp = value; }
        public double NominalTopUp { get => nominalTopUp; set => nominalTopUp = value; }
        public DateTime TanggalTopUp { get => tanggalTopUp; set => tanggalTopUp = value; }
        public string MetodePembayaran { get => metodePembayaran; set => metodePembayaran = value; }

        public static void TambahTopUp(TopUp t)
        {
            // 1. simpan history
            string sql1 =
                "INSERT INTO thistoryTopUp(IdTopUp, IdUser, UangMasuk, WaktuTopUp, MetodeBayar) VALUES (" +
                "'" + t.IdTopUp + "', " +
                "'" + t.UserTopUp.UserID + "', " +
                t.NominalTopUp + ", " +
                "'" + t.TanggalTopUp.ToString("yyyy-MM-dd HH:mm:ss") + "', " +
                "'" + t.MetodePembayaran + "')";

            Koneksi.JalankanPerintahDML(sql1);
        }

        public static void TambahTransaksi(TopUp t)
        {
            // 2. simpan transaksi
            string sql2 = "INSERT INTO `mydb`.`thistorytopup` (IdTopUp, IdUser, UangKeluar, WaktuTopUp, MetodeBayar) " +
                $"VALUES ('{t.IdTopUp}', '{t.UserTopUp.UserID}', '{t.nominalTopUp}', '{t.TanggalTopUp.ToString("yyyy-MM-dd HH:mm:ss")}', '{t.MetodePembayaran}');";

            Koneksi.JalankanPerintahDML(sql2);
        }


        public void TopupSaldo(TopUp nominalTopup)
        {
            userTopUp.UpdateSaldoUser(nominalTopUp, userTopUp.UserID);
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

    }
}
