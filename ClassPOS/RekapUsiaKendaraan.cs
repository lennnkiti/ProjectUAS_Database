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

        public static List<RekapUsiaKendaraan> BacaRekapUsia()
        {
            List<RekapUsiaKendaraan> listHasil = new List<RekapUsiaKendaraan>();

            string sql =
                "SELECT " +
                "CASE " +
                "WHEN TIMESTAMPDIFF(YEAR, TahunProduksi, CURDATE()) <= 1 THEN '1 Tahun' " +
                "WHEN TIMESTAMPDIFF(YEAR, TahunProduksi, CURDATE()) BETWEEN 2 AND 3 THEN '3 Tahun' " +
                "WHEN TIMESTAMPDIFF(YEAR, TahunProduksi, CURDATE()) BETWEEN 4 AND 5 THEN '> 5 Tahun' " +
                "WHEN TIMESTAMPDIFF(YEAR, TahunProduksi, CURDATE()) > 10 THEN '> 10 Tahun' " +
                "END AS KelompokUsia, " +
                "COUNT(*) AS Jumlah " +
                "FROM tkendaraan " +
                "GROUP BY KelompokUsia";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            while (dr.Read())
            {
                RekapUsiaKendaraan r = new RekapUsiaKendaraan(
                    dr.GetString(0),
                    dr.GetInt32(1)
                );

                listHasil.Add(r);
            }

            dr.Close();
            return listHasil;
        }


    }
}
