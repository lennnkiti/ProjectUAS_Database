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
        private string platNomorDriver;
        private string jenisKelaminDriver;
        private User namaDriver;

        public Driver()
        {
            this.KodeDriver = "";
            this.StatusDriver = "";
            this.RatingDriver = 0;
            this.NamaDriver = new User();
        }

        public Driver(string kodeDriver, string statusDriver, double ratingDriver, User user)
        {
            this.KodeDriver = kodeDriver;
            this.StatusDriver = statusDriver;
            this.RatingDriver = ratingDriver;
            this.NamaDriver = user;
        }

        public string KodeDriver { get => kodeDriver; set => kodeDriver = value; }
        public string StatusDriver { get => statusDriver; set => statusDriver = value; }
        public double RatingDriver { get => ratingDriver; set => ratingDriver = value; }
        public User NamaDriver { get => namaDriver; set => namaDriver = value; }
        public string PlatNomorDriver { get => platNomorDriver; set => platNomorDriver = value; }
        public string JenisKelaminDriver { get => jenisKelaminDriver; set => jenisKelaminDriver = value; }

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

                driver.NamaDriver = userDriver;
            }

            return driver; // null = tidak ada driver
        }

    }
}
