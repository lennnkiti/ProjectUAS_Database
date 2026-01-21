using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class Driver
    {
        private string kodeDriver;
        private string statusDriver;
        private double ratingDriver;
        private User userDriver;

        public Driver()
        {
            this.KodeDriver = "";
            this.StatusDriver = "";
            this.RatingDriver = 0;
            this.UserDriver = new User();
        }

        public Driver(string kodeDriver, string statusDriver, double ratingDriver, User user)
        {
            this.KodeDriver = kodeDriver;
            this.StatusDriver = statusDriver;
            this.RatingDriver = ratingDriver;
            this.UserDriver = user;
        }

        public string KodeDriver { get => kodeDriver; set => kodeDriver = value; }
        public string StatusDriver { get => statusDriver; set => statusDriver = value; }
        public double RatingDriver { get => ratingDriver; set => ratingDriver = value; }
        public User UserDriver { get => userDriver; set => userDriver = value; }

        public static Driver AmbilDriver()
        {
            Driver driver = null;

            string perintah = @"
    SELECT d.KodeDriver, d.Rating, u.IdUser, u.Nama
    FROM tdriver d
    INNER JOIN tkendaraan k ON d.KodeKendaraan = k.KodeKendaraan
    WHERE k.StatusKendaraan = 'Aktif'
    AND (YEAR(CURDATE()) - k.TahunProduksi) <= 10
    LIMIT 1;
    ";

            MySqlDataReader drHasil = Koneksi.JalankanPerintahSelect(perintah);
            
            if (drHasil.Read())
            {
                driver = new Driver();
                driver.KodeDriver = drHasil["KodeDriver"].ToString();
                driver.RatingDriver = double.Parse(drHasil["Rating"].ToString());

                User userDriver = new User();
                userDriver.UserID = drHasil["IdUser"].ToString();
                userDriver.Nama = drHasil["Nama"].ToString();

                driver.UserDriver = userDriver;
            }

            return driver; // null = tidak ada driver
        }
        public static string AmbilIdKendaraan(string idUserDriver)
        {
            string sql =
                "SELECT IdKendaraan FROM tkendaraan" +
                "WHERE IdUser = '" + idUserDriver + "'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            if (dr.Read())
                return dr.GetValue(0).ToString();
            else
                return null;
        }
        public static void UpdateRating(string kodeDriver, int ratingBaru)
        {
            string sql =
                "UPDATE tdriver SET " +
                "RatingTotal = RatingTotal + " + ratingBaru + ", " +
                "JumlahRating = JumlahRating + 1, " +
                "RatingRata = (RatingTotal + " + ratingBaru + ") / (JumlahRating + 1) " +
                "WHERE KodeDriver = '" + kodeDriver + "'";

            Koneksi.JalankanPerintahDML(sql);
        }

        public static double AmbilSaldo(string idDriver)
        {
            string sql =
                "SELECT Saldo FROM tuser WHERE IdUser = '" + idDriver + "'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            if (dr.Read())
                return dr.GetDouble("Saldo");

            return 0;
        }



    }
}
