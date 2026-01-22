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
        private List<DetailNotaGasRide> listDetailGasRide;
        private List<DetailNotaGasKan> listDetailGasKan;

        public string NomorNota { get => nomorNota; set => nomorNota = value; }
        public RequestOrder Request { get => request; set => request = value; }
        public DateTime WaktuSelesai { get => waktuSelesai; set => waktuSelesai = value; }
        public string MetodePembayaran { get => metodePembayaran; set => metodePembayaran = value; }
        public double TotalHarga { get => totalHarga; set => totalHarga = value; }
        public double Rating { get => rating; set => rating = value; }
        public List<DetailNotaGasRide> ListDetailGasRide { get => listDetailGasRide; set => listDetailGasRide = value; }
        public List<DetailNotaGasKan> ListDetailGasKan { get => listDetailGasKan; set => listDetailGasKan = value; }

        public NotaGasLivery()
        {
            this.NomorNota = "";
            this.Request = null;
            this.TotalHarga = 0;
            this.WaktuSelesai = DateTime.Now;
            this.Rating = 0;
            this.MetodePembayaran = "";
            this.ListDetailGasRide = new List<DetailNotaGasRide>();
            this.ListDetailGasKan = new List<DetailNotaGasKan>();
        }

        public NotaGasLivery(string nomorNota, RequestOrder request, double totalHarga, DateTime waktuSelesai, double rating, string metodePembayaran, List<DetailNotaGasRide> listDetailRide, List<DetailNotaGasKan> listDetailKan)
        {
            this.NomorNota = nomorNota;
            this.Request = request;
            this.TotalHarga = totalHarga;
            this.WaktuSelesai = waktuSelesai;
            this.Rating = rating;
            this.MetodePembayaran = metodePembayaran;
            this.ListDetailGasRide = listDetailRide;
            this.ListDetailGasKan = listDetailKan;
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

        public static void TambahData(NotaGasLivery nota)
        {
            // 1. Simpan Header Nota
            string sqlHeader = string.Format("INSERT INTO tnotagaslivery (NomorNota, WaktuTransaksiAkhir, Rating, IDRequestOrder) VALUES ('{0}', '{1}', {2}, '{3}')",
                nota.NomorNota,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                nota.Rating,
                nota.Request.IdRequestOrder);

            Koneksi.JalankanPerintahDML(sqlHeader);

            // 2. Cek apakah ini GasKan (Pakai nama property yang BENAR: ListDetailGasKan)
            if (nota.ListDetailGasKan != null && nota.ListDetailGasKan.Count > 0)
            {
                DetailNotaGasKan.TambahDetail(nota.NomorNota, nota.ListDetailGasKan);
            }
        }


    }
}
