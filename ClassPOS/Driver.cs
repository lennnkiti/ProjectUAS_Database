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
        private double saldoDriver;

        public Driver()
        {
            this.KodeDriver = "";
            this.StatusDriver = "";
            this.RatingDriver = 0;
            this.UserDriver = new User();
            this.SaldoDriver = 0;
        }

        public Driver(string kodeDriver, User userDriver, string statusDriver, double ratingDriver, double saldoDriver)
        {
            this.KodeDriver = kodeDriver;
            this.StatusDriver = statusDriver;
            this.RatingDriver = ratingDriver;
            this.UserDriver = userDriver;
            this.SaldoDriver = saldoDriver;
        }

        public string KodeDriver { get => kodeDriver; set => kodeDriver = value; }
        public string StatusDriver { get => statusDriver; set => statusDriver = value; }
        public double RatingDriver { get => ratingDriver; set => ratingDriver = value; }
        public User UserDriver { get => userDriver; set => userDriver = value; }
        public double SaldoDriver { get => saldoDriver; set => saldoDriver = value; }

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
            // Hitung rata-rata baru dari tabel history (NotaGasLivery)
            string sqlAvg =
                "SELECT AVG(n.Rating) FROM tnotagaslivery n " +
                "INNER JOIN trequestorder r ON n.IDRequestOrder = r.IDRequestOrder " +
                "INNER JOIN tkendaraan k ON r.IdKendaraan = k.IdKendaraan " +
                "WHERE k.KodeDriver = '" + kodeDriver + "'";

            double rata2 = 0;
            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sqlAvg);
            if (dr.Read() && dr[0] != DBNull.Value)
            {
                rata2 = Convert.ToDouble(dr[0]);
            }
            dr.Close();

            // Update tabel Driver
            string sqlUpdate =
                "UPDATE tdriver SET RatingDriver = " + rata2.ToString(System.Globalization.CultureInfo.InvariantCulture) +
                " WHERE KodeDriver = '" + kodeDriver + "'";

            Koneksi.JalankanPerintahDML(sqlUpdate);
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
        // 1. Generate Kode Otomatis (D01, D02, dst)
        public static string GenerateKode()
        {
            string kodeBaru = "D01";
            // Cek kode terakhir di tabel tdriver
            string sql = "SELECT MAX(KodeDriver) FROM tdriver";
            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            if (dr.Read() && dr[0] != DBNull.Value)
            {
                string kodeLama = dr.GetString(0);
                // Ambil angka setelah 'D', tambah 1, lalu format ke 2 digit
                int angka = int.Parse(kodeLama.Substring(1)) + 1;
                kodeBaru = "D" + angka.ToString("D2");
            }
            dr.Close();
            return kodeBaru;
        }

        // 2. Tambah Data ke Database
        public static void TambahData(Driver objekTambah)
        {
            // Masukkan data ke tdriver menggunakan IdUser dari objek User
            string sql = $"INSERT INTO tdriver (KodeDriver, IdUser, StatusDriver, RatingDriver, SaldoDriver) " +
                         $"VALUES ('{objekTambah.KodeDriver}', '{objekTambah.UserDriver.UserID}', {objekTambah.StatusDriver}, {objekTambah.RatingDriver}, {objekTambah.SaldoDriver})";

            Koneksi.JalankanPerintahDML(sql);
        }

        // 3. Method Hitung Tips (Sesuai permintaan: pakai method)
        public static double HitungTips(double totalTransaksi)
        {
            // Rumus: 20% dari nilai transaksi
            return totalTransaksi * 0.2;
        }
    }
}
