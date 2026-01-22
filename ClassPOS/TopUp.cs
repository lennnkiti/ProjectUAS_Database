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
            this.idTopUp = "";
            this.userTopUp = new User();
            this.nominalMasuk = 0;
            this.tanggalTopUp = DateTime.Now;
            this.metodePembayaran = "";
            this.nominalKeluar = 0;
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

        public static List<TopUp> BacaTopUp(string idUser)
        {
            List<TopUp> listTransaksi = new List<TopUp>();

            // 1. set perintah: Tambahkan WHERE dan COALESCE untuk keamanan data NULL
            string perintah = "select IDTopUp, IDUser, " +
                              "COALESCE(UangMasuk, 0), " +
                              "COALESCE(UangKeluar, 0), " +
                              "COALESCE(WaktuTopUp, '2026-01-01'), " +
                              "COALESCE(MetodeBayar, '-') " +
                              "from thistorytopup " +
                              $"where IDUser = '{idUser}';";

            // 2. execute perintah
            MySqlDataReader dariHasil = Koneksi.JalankanPerintahSelect(perintah);

            // 3. baca hasil dari datareader, pindahkan ke list
            while (dariHasil.Read())
            {
                TopUp t = new TopUp();
                t.IdTopUp = dariHasil.GetValue(0).ToString();

                // Cara menangani "cannot convert string to class User"
                User vUserID = new User();
                t.UserTopUp = vUserID;
                vUserID.UserID = dariHasil.GetValue(1).ToString();

                // Langsung Convert (Aman karena sudah di-COALESCE di SQL)
                t.NominalMasuk = Convert.ToInt32(dariHasil.GetValue(2));
                t.NominalKeluar = Convert.ToInt32(dariHasil.GetValue(3));

                t.TanggalTopUp = DateTime.Parse(dariHasil.GetValue(4).ToString());
                t.MetodePembayaran = dariHasil.GetValue(5).ToString();

                listTransaksi.Add(t);
            }
            dariHasil.Close();
            return listTransaksi;
        }
    }
}
