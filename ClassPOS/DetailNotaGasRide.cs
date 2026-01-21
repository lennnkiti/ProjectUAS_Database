using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassPOS;

namespace ClassPOS
{
    public class DetailNotaGasRide
    {
        private string jenisBiaya;
        private string keterangan;
        private double jumlah;

        public DetailNotaGasRide()
        {
            this.JenisBiaya = "";
            this.Keterangan = "";
            this.Jumlah = 0;
        }

        public DetailNotaGasRide(string jenisBiaya, string keterangan, double jumlah)
        {
            this.JenisBiaya = jenisBiaya;
            this.Keterangan = keterangan;
            this.Jumlah = jumlah;
        }

        public string JenisBiaya { get => jenisBiaya; set => jenisBiaya = value; }
        public string Keterangan { get => keterangan; set => keterangan = value; }
        public double Jumlah { get => jumlah; set => jumlah = value; }

        public static void TambahData(string noNota, string jenis, string keterangan, double jumlah)
        {
            // Kita paksa jumlah menjadi (int) agar tidak ada koma/titik yang bikin SQL error
            // SQL tidak butuh tanda kutip untuk angka
            string sql = "INSERT INTO tdetailnotagasride (NomorNota, JenisBiaya, Keterangan, Jumlah) " +
                         "VALUES ('" + noNota + "', '" + jenis + "', '" + keterangan + "', " + jumlah + ")";

            // Jalankan langsung ke database
            Koneksi.JalankanPerintahDML(sql);
        }
    }
}
