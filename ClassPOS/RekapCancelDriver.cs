using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class RekapCancelDriver
    {
        private string alasan;
        private string namaDriver;
        private int jumlah;

        // Constructor
        public RekapCancelDriver()
        {
            this.Alasan = "";
            this.NamaDriver = "";
            this.Jumlah = 0;
        }

        public RekapCancelDriver(string alasan, string namaDriver, int jumlah)
        {
            this.Alasan = alasan;
            this.NamaDriver = namaDriver;
            this.Jumlah = jumlah;
        }

        // Properties
        public string Alasan { get => alasan; set => alasan = value; }
        public string NamaDriver { get => namaDriver; set => namaDriver = value; }
        public int Jumlah { get => jumlah; set => jumlah = value; }
        public static List<RekapCancelDriver> AmbilRekapCancel(DateTime tglMulai, DateTime tglSelesai)
        {
            List<RekapCancelDriver> listHasil = new List<RekapCancelDriver>();

            // Query dengan LEFT JOIN berantai agar data NULL (tanpa driver) tetap muncul
            string sql = "SELECT c.AlasanCancel, IFNULL(u.Nama, 'Belum Ada Driver') AS Driver, COUNT(c.IdCancelOrder) " +
                         "FROM tcancelorder c " +
                         "INNER JOIN trequestorder r ON c.IDRequestOrder = r.IDRequestOrder " +
                         "LEFT JOIN tkendaraan k ON r.IdKendaraan = k.IdKendaraan " +
                         "LEFT JOIN tdriver d ON k.KodeDriver = d.KodeDriver " +
                         "LEFT JOIN tuser u ON d.IdUser = u.IdUser " +
                         "WHERE c.WaktuCancel >= '" + tglMulai.ToString("yyyy-MM-dd") + " 00:00:00' " +
                         "AND c.WaktuCancel <= '" + tglSelesai.ToString("yyyy-MM-dd") + " 23:59:59' " +
                         "GROUP BY c.AlasanCancel, u.Nama " +
                         "ORDER BY c.AlasanCancel ASC";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            while (dr.Read())
            {
                RekapCancelDriver rc = new RekapCancelDriver();
                rc.Alasan = dr.GetValue(0).ToString();
                rc.NamaDriver = dr.GetValue(1).ToString();
                rc.Jumlah = int.Parse(dr.GetValue(2).ToString());
                listHasil.Add(rc);
            }
            dr.Close();
            return listHasil;
        }
    }
}
