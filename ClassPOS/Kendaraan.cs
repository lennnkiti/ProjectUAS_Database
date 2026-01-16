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

    }
}
