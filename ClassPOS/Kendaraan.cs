using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class Kendaraan
    {
        private string idKendaraan;
        private string platNomor;
        private string merkKendaraan;
        private string statusKendaraan;
        private DateTime tahunProduksi;
        private Driver driverKendaraan;

        private int usia;
        private string actionText;

        public Kendaraan()
        {
            this.IdKendaraan = "";
            this.PlatNomor = "";
            this.MerkKendaraan = "";
            this.StatusKendaraan = "";
            this.TahunProduksi = DateTime.Now;
            this.DriverKendaraan = new Driver();
        }

        public Kendaraan(string idKendaraan, string platNomor, string merkKendaraan, string statusKendaraan, DateTime tahunProduksi, Driver driverKendaraan)
        {
            this.IdKendaraan = idKendaraan;
            this.PlatNomor = platNomor;
            this.MerkKendaraan = merkKendaraan;
            this.StatusKendaraan = statusKendaraan;
            this.TahunProduksi = tahunProduksi;
            this.DriverKendaraan = driverKendaraan;
        }
        public string IdKendaraan { get => idKendaraan; set => idKendaraan = value; }
        public string PlatNomor { get => platNomor; set => platNomor = value; }
        public string MerkKendaraan { get => merkKendaraan; set => merkKendaraan = value; }
        public string StatusKendaraan { get => statusKendaraan; set => statusKendaraan = value; }
        public DateTime TahunProduksi { get => tahunProduksi; set => tahunProduksi = value; }
        public Driver DriverKendaraan { get => driverKendaraan; set => driverKendaraan = value; }
        public int Usia { get => usia; set => usia = value; }
        public string ActionText { get => actionText; set => actionText = value; }

        public static string AmbilIdKendaraanByIdUser(string idUserDriver)
        {
            string sql =
                "SELECT k.IdKendaraan " +
                "FROM tkendaraan k " +
                "INNER JOIN tdriver d ON k.KodeDriver = d.KodeDriver " +
                "WHERE d.IdUser = '" + idUserDriver + "' " +
                "AND k.StatusKendaraan = 'Aktif'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            if (dr.Read())
                return dr.GetValue(0).ToString();
            else
                return null;
        }
        public static void TambahData(Kendaraan objekTambah)
        {
            string tglSql = objekTambah.TahunProduksi.ToString("yyyy-MM-dd");

            string perintah = $"INSERT INTO tkendaraan (IdKendaraan, MerkKendaraan, TahunProduksi, StatusKendaraan, KodeDriver, PlatNomor) " +
                              $"VALUES ('{objekTambah.IdKendaraan}', '{objekTambah.MerkKendaraan}', '{tglSql}', " +
                              $"'{objekTambah.StatusKendaraan}', '{objekTambah.DriverKendaraan.KodeDriver}', '{objekTambah.PlatNomor}')";

            Koneksi.JalankanPerintahDML(perintah);
        }
        public static string GenerateIdKendaraan()
        {
            string idBaru = "01"; 

            string perintah = "SELECT MAX(IdKendaraan) FROM tkendaraan";
            MySqlDataReader drHasil = Koneksi.JalankanPerintahSelect(perintah);

            if (drHasil.Read() && drHasil[0] != DBNull.Value)
            {
                // Ambil ID terakhir, ubah ke int, lalu tambah 1
                int lastNumber = int.Parse(drHasil.GetString(0));
                int nextNumber = lastNumber + 1;

                // Format balik ke string 2 digit (misal: 02, 03, dst)
                idBaru = nextNumber.ToString("D2");
            }
            drHasil.Close(); 
            return idBaru;
        }

        // Tambahkan di dalam class Kendaraan
        public static bool IsMotorBaru(string idUserDriver)
        {
            // Mengambil tahun produksi motor aktif milik driver
            string sql = "SELECT YEAR(k.TahunProduksi) FROM tkendaraan k " +
                         "INNER JOIN tdriver d ON k.KodeDriver = d.KodeDriver " +
                         "WHERE d.IdUser = '" + idUserDriver + "' AND k.StatusKendaraan = 'Aktif'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);
            if (dr.Read() && dr[0] != DBNull.Value)
            {
                int tahunProduksi = int.Parse(dr.GetValue(0).ToString());
                // Berdasarkan context project di tahun 2026
                int usia = 2026 - tahunProduksi;
                return usia < 3; // True jika usia 0, 1, atau 2 tahun
            }
            return false;
        }

        // Tambahkan di dalam class Kendaraan
        public static List<Kendaraan> BacaDataAuditMotor()
        {
            List<Kendaraan> listHasil = new List<Kendaraan>();
            string sql = "SELECT k.IdKendaraan, k.MerkKendaraan, k.TahunProduksi, k.PlatNomor, u.Nama, k.StatusKendaraan " +
                         "FROM tkendaraan k " +
                         "INNER JOIN tdriver d ON k.KodeDriver = d.KodeDriver " +
                         "INNER JOIN tuser u ON d.IdUser = u.IdUser " +
                         "WHERE k.StatusKendaraan = 'Aktif'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);
            while (dr.Read())
            {
                Kendaraan k = new Kendaraan();
                k.IdKendaraan = dr.GetValue(0).ToString();
                k.MerkKendaraan = dr.GetValue(1).ToString();
                k.TahunProduksi = DateTime.Parse(dr.GetValue(2).ToString());
                k.PlatNomor = dr.GetValue(3).ToString();

                k.DriverKendaraan = new Driver();
                k.DriverKendaraan.UserDriver = new User();
                k.DriverKendaraan.UserDriver.Nama = dr.GetValue(4).ToString();
                k.StatusKendaraan = dr.GetValue(5).ToString();

                // LOGIKA PINDAH KE CLASS
                k.Usia = 2026 - k.TahunProduksi.Year;
                if (k.Usia >= 10) k.ActionText = "Nonaktifkan";
                else if (k.Usia >= 5) k.ActionText = "Reminder";
                else k.ActionText = "Aman";

                listHasil.Add(k);
            }
            dr.Close();
            return listHasil;
        }

        public static void JalankanNonaktif(string idKendaraan, string tindakan)
        {
            if (tindakan == "Nonaktifkan")
            {
                // 1. Update status di tabel kendaraan
                string sqlKendaraan = "UPDATE tkendaraan SET StatusKendaraan = 'Tidak Aktif' WHERE IdKendaraan = '" + idKendaraan + "'";
                Koneksi.JalankanPerintahDML(sqlKendaraan);

                // 2. Update status di tabel driver menjadi 0 (Tidak Aktif) menggunakan JOIN (Tanpa Subquery)
                string sqlDriver = "UPDATE tdriver d " +
                                   "INNER JOIN tkendaraan k ON d.KodeDriver = k.KodeDriver " +
                                   "SET d.StatusDriver = 0 " +
                                   "WHERE k.IdKendaraan = '" + idKendaraan + "'";
                Koneksi.JalankanPerintahDML(sqlDriver);
            }
        }

        // Method untuk mengecek status aktif dari sisi Driver
        public static string CekStatusLayananDriver(string idUser)
        {
            string hasil = "Aktif";
            // Ambil data status dan tahun produksi kendaraan milik driver
            string sql = "SELECT k.StatusKendaraan, k.TahunProduksi " +
                         "FROM tkendaraan k " +
                         "INNER JOIN tdriver d ON k.KodeDriver = d.KodeDriver " +
                         "WHERE d.IdUser = '" + idUser + "'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);
            if (dr.Read())
            {
                string status = dr.GetValue(0).ToString();
                DateTime tglProduksi = DateTime.Parse(dr.GetValue(1).ToString());
                int usia = 2026 - tglProduksi.Year; // Konteks project tahun 2026

                if (status == "Tidak Aktif")
                {
                    hasil = "Nonaktif";
                }
                else if (usia >= 5)
                {
                    hasil = "Reminder";
                }
            }
            dr.Close();
            return hasil;
        }

        public static string CekNotifikasiDriver(string idUserDriver)
        {
            string pesan = "Status Motor: Aman";
            // Query menggunakan JOIN untuk menghubungkan tdriver dan tkendaraan
            string sql = "SELECT k.StatusKendaraan, k.TahunProduksi " +
                         "FROM tkendaraan k " +
                         "INNER JOIN tdriver d ON k.KodeDriver = d.KodeDriver " +
                         "WHERE d.IdUser = '" + idUserDriver + "'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);
            if (dr.Read())
            {
                string status = dr.GetValue(0).ToString();
                DateTime tahunProduksi = DateTime.Parse(dr.GetValue(1).ToString());

                // Hitung usia motor (Kontekstual tahun 2026)
                int usia = 2026 - tahunProduksi.Year;

                // Logika pengecekan status dari Admin
                if (status == "Tidak Aktif")
                {
                    pesan = "PENTING: Motor Anda telah dinonaktifkan oleh Admin karena usia motor mencapai " + usia + " tahun.";
                }
                else if (usia >= 5)
                {
                    pesan = "REMINDER: Usia motor Anda sudah " + usia + " tahun. Harap periksa kelayakan kendaraan ke kantor pusat.";
                }
            }
            dr.Close();
            return pesan;
        }

    }
}
