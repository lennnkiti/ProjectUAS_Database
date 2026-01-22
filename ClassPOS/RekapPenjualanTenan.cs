using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class RekapPenjualanTenan
    {
        private string namaMenu;
        private string kategori;
        private int totalTerjual;
        private double totalOmzet;

        public RekapPenjualanTenan()
        {
            this.NamaMenu = "";
            this.Kategori = "";
            this.TotalTerjual = 0;
            this.TotalOmzet = 0;
        }

        public RekapPenjualanTenan(string namaMenu, string kategori, int totalTerjual, double totalOmzet)
        {
            this.NamaMenu = namaMenu;
            this.Kategori = kategori;
            this.TotalTerjual = totalTerjual;
            this.TotalOmzet = totalOmzet;
        }
        public string NamaMenu { get; set; }
        public string Kategori { get; set; }
        public int TotalTerjual { get; set; }
        public double TotalOmzet { get; set; }

        public static List<RekapPenjualanTenan> BacaRekap(string kodeTenan, DateTime tglAwal, DateTime tglAkhir)
        {
            List<RekapPenjualanTenan> listHasil = new List<RekapPenjualanTenan>();

            // Query menggunakan JOIN dasar untuk mendapatkan total terjual dan omzet
            string sql = "SELECT m.NamaMenu, m.KategoriMenu, SUM(d.Jumlah) AS Terjual, SUM(d.SubTotal) AS Omzet " +
                         "FROM tmenu m " +
                         "INNER JOIN tdetailnotagaskan d ON m.KodeMenu = d.KodeMenu " +
                         "INNER JOIN tnotagaslivery n ON d.NomorNota = n.NomorNota " +
                         "WHERE m.KodeTenan = '" + kodeTenan + "' " +
                         "AND n.WaktuTransaksiAkhir BETWEEN '" + tglAwal.ToString("yyyy-MM-dd") + " 00:00:00' " +
                         "AND '" + tglAkhir.ToString("yyyy-MM-dd") + " 23:59:59' " +
                         "GROUP BY m.NamaMenu, m.KategoriMenu";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);
            while (dr.Read())
            {
                RekapPenjualanTenan rekap = new RekapPenjualanTenan();
                rekap.NamaMenu = dr.GetValue(0).ToString();
                rekap.Kategori = dr.GetValue(1).ToString();
                rekap.TotalTerjual = int.Parse(dr.GetValue(2).ToString());
                rekap.TotalOmzet = double.Parse(dr.GetValue(3).ToString());
                listHasil.Add(rekap);
            }
            dr.Close();
            return listHasil;
        }

        // Method tambahan untuk mendapatkan KodeTenan berdasarkan IdUser (karena ttenan tidak punya IdUser di dump)
        // Jika skema databasemu KodeTenan sama dengan IdUser, sesuaikan di sini.
        public static string AmbilKodeTenan(string idUser)
        {
            string kode = "";
            // Query langsung ke tabel ttenan karena sekarang sudah ada IdUser
            string sql = "SELECT KodeTenan FROM ttenan WHERE IdUser = '" + idUser + "'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);
            if (dr.Read())
            {
                kode = dr.GetValue(0).ToString();
            }
            dr.Close();
            return kode;
        }
    }
}
