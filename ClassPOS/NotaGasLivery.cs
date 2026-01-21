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
        private DateTime waktuSelesai;
        private string metodePembayaran;
        private double totalHarga;
        private double rating;
        private List<DetailNotaGasRide> listDetail;

        public NotaGasLivery()
        {
            this.NomorNota = "";
            this.Request = null;
            this.TotalHarga = 0;
            this.WaktuSelesai = DateTime.Now;
            this.Rating = 0;
            this.MetodePembayaran = "";
            this.ListDetail = new List<DetailNotaGasRide>();
        }

        public NotaGasLivery(string nomorNota, RequestOrder request, double totalHarga, DateTime waktuSelesai, double rating, string metodePembayaran, List<DetailNotaGasRide> listDetail)
        {
            this.NomorNota = nomorNota;
            this.Request = request;
            this.TotalHarga = totalHarga;
            this.WaktuSelesai = waktuSelesai;
            this.Rating = rating;
            this.MetodePembayaran = metodePembayaran;
            this.ListDetail = listDetail;
        }

        public string NomorNota { get => nomorNota; set => nomorNota = value; }
        public RequestOrder Request { get => request; set => request = value; }
        public DateTime WaktuSelesai { get => waktuSelesai; set => waktuSelesai = value; }
        public double Rating { get => rating; set => rating = value; }
        public double TotalHarga { get => totalHarga; set => totalHarga = value; }
        public string MetodePembayaran { get => metodePembayaran; set => metodePembayaran = value; }
        public List<DetailNotaGasRide> ListDetail { get => listDetail; set => listDetail = value; }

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
                "(NomorNota, WaktuTransaksiAkhir, Rating, IDRequestOrder) VALUES (" +
                "'" + nomorNota + "', " +
                "'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "', " +
                rating + ", " +
                "'" + idRequestOrder + "')";

            Koneksi.JalankanPerintahDML(sql);
        }


    }
}
