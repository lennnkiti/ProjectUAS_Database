using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class NotaGasLivery
    {
        private string nomorNota;
        private RequestOrder request;
        private DateTime tanggalTransaksi;
        private DateTime waktuSelesai;
        private double rating;

        public NotaGasLivery(string nomorNota, RequestOrder request, DateTime tanggalTransaksi, DateTime waktuSelesai, double rating)
        {
            this.NomorNota = nomorNota;
            this.Request = request;
            this.TanggalTransaksi = tanggalTransaksi;
            this.WaktuSelesai = waktuSelesai;
            this.Rating = rating;
        }

        public string NomorNota { get => nomorNota; set => nomorNota = value; }
        public RequestOrder Request { get => request; set => request = value; }
        public DateTime TanggalTransaksi { get => tanggalTransaksi; set => tanggalTransaksi = value; }
        public DateTime WaktuSelesai { get => waktuSelesai; set => waktuSelesai = value; }
        public double Rating { get => rating; set => rating = value; }

        public static void BuatNotaDariRequest(RequestOrder req)
        {
            string sql =
                "INSERT INTO tnotagaslivery " +
                "(NomorNota, IDRequestOrder, IdUser, KodeDriver, IdKendaraan, " +
                "LokasiAwal, LokasiAkhir, JarakKM, TotalHarga, WaktuTransaksi) VALUES (" +
                "'" + GenerateNomorNota() + "', " +
                "'" + req.IdRequestOrder + "', " +
                "'" + req.Pemesan.UserID + "', " +
                "'" + req.Driver.KodeDriver + "', " +
                "'" + req.Kendaraan.IdKendaraan + "', " +
                "'" + req.LokasiAwal.IdLokasi + "', " +
                "'" + req.LokasiAkhir.IdLokasi + "', " +
                req.JarakKM + ", " +
                req.TotalHarga + ", NOW())";

            Koneksi.JalankanPerintahDML(sql);
        }

        public static string GenerateNomorNota()
        {
            string hasil = "NT001";
            string sql = "SELECT MAX(NomorNota) FROM tnotagaslivery";
            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            if (dr.Read() && dr[0] != DBNull.Value)
            {
                int nomor = int.Parse(dr.GetString(0).Substring(2)) + 1;
                hasil = "NT" + nomor.ToString("000");
            }
            return hasil;
        }
        public static void UpdateRating(string idRequestOrder, int rating)
        {
            string perintah =
                "UPDATE tnotagaslivery SET Rating = " + rating +
                " WHERE IDRequestOrder = '" + idRequestOrder + "'";

            Koneksi.JalankanPerintahDML(perintah);
        }
        public static void SimpanRating(string idRequestOrder, int rating)
        {
            string sql =
                "UPDATE tnotagaslivery SET Rating = " + rating +
                " WHERE IDRequestOrder = '" + idRequestOrder + "'";

            Koneksi.JalankanPerintahDML(sql);
        }

        public static void TambahData(string nomorNota, string idRequestOrder, double rating)
        {
            string sql =
                "INSERT INTO tnotagaslivery " +
                "(NomorNota, TanggalTransaksi, WaktuTransaksiAkhir, MetodePembayaran, Rating, IDRequestOrder) VALUES (" +
                "'" + nomorNota + "', " +
                "'" + DateTime.Now.ToString("yyyy-MM-dd") + "', " +
                "'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "', " +
                "'GasMon', " +
                rating + ", " +
                "'" + idRequestOrder + "')";

            Koneksi.JalankanPerintahDML(sql);
        }

        
    }
}
