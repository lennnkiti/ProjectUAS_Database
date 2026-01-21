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
            drHasil.Close(); // WAJIB TUTUP biar nggak error 'Connection already open'
            return idBaru;
        }
    }
}
