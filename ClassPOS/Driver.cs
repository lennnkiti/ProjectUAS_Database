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
                double nilaiRata2 = Convert.ToDouble(dr[0]);
                rata2 = Math.Round(nilaiRata2, 2);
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


        // Method buat nambah saldo ke sistem Driver 
        public static void TambahSaldoSistem(string kodeDriver, double nominal)
        {
            string sql = "UPDATE tdriver SET SaldoDriver = SaldoDriver + " + nominal +
                         " WHERE KodeDriver = '" + kodeDriver + "'";
            Koneksi.JalankanPerintahDML(sql);
        }

        // Method buat narik saldo dari sistem Driver
        public static void TarikSaldoSistem(string kodeDriver, double nominal)
        {
            string sql = "UPDATE tdriver SET SaldoDriver = SaldoDriver - " + nominal +
                         " WHERE KodeDriver = '" + kodeDriver + "'";
            Koneksi.JalankanPerintahDML(sql);
        }

        public static Driver AmbilDataDriver(string idUser)
        {
            string sql = "SELECT * FROM tdriver WHERE IdUser = '" + idUser + "'";
            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            if (dr.Read())
            {
                Driver d = new Driver();
                d.KodeDriver = dr["KodeDriver"].ToString();

                if (dr["SaldoDriver"] != DBNull.Value && dr["SaldoDriver"].ToString() != "")
                {
                    // Convert.ToDouble lebih aman daripada double.Parse
                    d.SaldoDriver = Convert.ToDouble(dr["SaldoDriver"]);
                }
                else
                {
                    d.SaldoDriver = 0;
                }

                if (dr["RatingDriver"] != DBNull.Value && dr["RatingDriver"].ToString() != "")
                {
                    d.RatingDriver = Convert.ToDouble(dr["RatingDriver"]);
                }
                else
                {
                    d.RatingDriver = 0;
                }
                return d;
            }
            return null;
        }


        public static string GenerateIdPenarikan()
        {
            int maxId = 0; // Mulai dari 0

            // Ambil semua ID yang ada di tabel
            string sql = "SELECT IdPenarikan FROM thistorypenarikan";
            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            while (dr.Read())
            {
                if (dr[0] != DBNull.Value)
                {
                    string idLama = dr.GetString(0);

                    // Coba paksa ubah jadi angka
                    // Kalau isinya "WD" dia bakal gagal (false) dan dilewati
                    // Kalau isinya "1", "2", "100" dia bakal sukses
                    if (int.TryParse(idLama, out int angka))
                    {
                        if (angka > maxId)
                        {
                            maxId = angka; // Simpan angka terbesar yang ketemu
                        }
                    }
                }
            }
            dr.Close();

            // ID Baru adalah angka terbesar + 1
            // Hasilnya bakal jadi string: "1", "2", "3", dst.
            return (maxId + 1).ToString();
        }

        public static void SimpanHistoryPenarikan(string idPenarikan, DateTime waktu, double nominal, string kodeDriver)
        {
            
            string sql = $"INSERT INTO thistorypenarikan (IdPenarikan, TanggalPenarikan, JumlahPenarikan, KodeDriver) " +
                         $"VALUES ('{idPenarikan}', '{waktu.ToString("yyyy-MM-dd HH:mm:ss")}', {nominal}, '{kodeDriver}')";

            Koneksi.JalankanPerintahDML(sql);
        }

        // Di dalam class Driver

        public static List<RiwayatPenarikanDriver> AmbilHistoryPenarikan(string idUser)
        {
            List<RiwayatPenarikanDriver> list = new List<RiwayatPenarikanDriver>();

            // Query bersih: Cuma ambil ID, Tanggal, dan Jumlah
            string sql = @"
        SELECT h.IdPenarikan, h.TanggalPenarikan, h.JumlahPenarikan 
        FROM thistorypenarikan h
        INNER JOIN tdriver d ON h.KodeDriver = d.KodeDriver
        WHERE d.IdUser = '" + idUser + @"'
        ORDER BY h.TanggalPenarikan DESC";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            while (dr.Read())
            {
                RiwayatPenarikanDriver riwayat = new RiwayatPenarikanDriver();

                riwayat.IdPenarikan = dr["IdPenarikan"].ToString();
                riwayat.Waktu = DateTime.Parse(dr["TanggalPenarikan"].ToString());
                riwayat.Nominal = Convert.ToDouble(dr["JumlahPenarikan"]);

                // GAK ADA LAGI MAPPING STATUS DISINI

                list.Add(riwayat);
            }
            dr.Close();
            return list;
        }
    }
}
