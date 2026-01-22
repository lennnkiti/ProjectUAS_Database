using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class RekapUsiaKendaraan
    {
        private string kelompokUsia;
        private int jumlah;

        public RekapUsiaKendaraan()
        {
            this.KelompokUsia = "";
            this.Jumlah = 0;
        }

        public RekapUsiaKendaraan(string kelompokUsia, int jumlah)
        {
            this.KelompokUsia = kelompokUsia;
            this.Jumlah = jumlah;
        }

        public string KelompokUsia { get => kelompokUsia; set => kelompokUsia = value; }
        public int Jumlah { get => jumlah; set => jumlah = value; }

        public static List<RekapUsiaKendaraan>AmbilRekapUsia()
        {
            List<RekapUsiaKendaraan> listHasil = new List<RekapUsiaKendaraan>();

            // Query langsung ke tkendaraan tanpa join ke transaksi agar semua kategori muncul
            string sql = "SELECT " +
                         "CASE " +
                         "  WHEN (2026 - YEAR(TahunProduksi)) < 3 THEN 'Motor Baru (< 3 Thn)' " +
                         "  WHEN (2026 - YEAR(TahunProduksi)) < 5 THEN 'Motor Aman (3-4 Thn)' " +
                         "  WHEN (2026 - YEAR(TahunProduksi)) < 10 THEN 'Motor Reminder (5-9 Thn)' " +
                         "  ELSE 'Motor Tua (>= 10 Thn)' " +
                         "END AS KelompokUsia, " +
                         "COUNT(IdKendaraan) " +
                         "FROM tkendaraan " +
                         "GROUP BY KelompokUsia " +
                         "ORDER BY KelompokUsia ASC";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            while (dr.Read())
            {
                RekapUsiaKendaraan r = new RekapUsiaKendaraan();
                r.KelompokUsia = dr.GetValue(0).ToString();
                r.Jumlah = int.Parse(dr.GetValue(1).ToString());
                listHasil.Add(r);
            }
            dr.Close();
            return listHasil;
        }
    }
}
