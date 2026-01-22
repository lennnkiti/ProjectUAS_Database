using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class NotaGasLiveryView
    {
        private string nomorNota;
        private DateTime tanggalTransaksi;
        private string metodePembayaran;
        private double totalHarga;
        private double rating;
        private string jenisLayanan;

        private List<DetailNotaGasRide> listDetail;
        public NotaGasLiveryView()
        {
            this.NomorNota = "";
            this.TanggalTransaksi = DateTime.Now;
            this.MetodePembayaran = "";
            this.TotalHarga = 0;
            this.Rating = 0;
            this.ListDetail = new List<DetailNotaGasRide>();
            this.JenisLayanan = "";
        }

        public NotaGasLiveryView(string nomorNota, DateTime tanggalTransaksi, string metodePembayaran, double totalHarga, double rating, string jenisLayanan)
        {
            this.NomorNota = nomorNota;
            this.TanggalTransaksi = tanggalTransaksi;
            this.MetodePembayaran = metodePembayaran;
            this.TotalHarga = totalHarga;
            this.Rating = rating;
            this.ListDetail = new List<DetailNotaGasRide>();
            this.JenisLayanan = jenisLayanan;
        }

        public string NomorNota { get => nomorNota; set => nomorNota = value; } 
        public DateTime TanggalTransaksi { get => tanggalTransaksi; set => tanggalTransaksi = value; }
        public string MetodePembayaran { get => metodePembayaran; set => metodePembayaran = value; }
        public double TotalHarga { get => totalHarga; set => totalHarga = value; }
        public double Rating { get => rating; set => rating = value; }
        public List<DetailNotaGasRide> ListDetail { get => listDetail; set => listDetail = value; }
        public string JenisLayanan { get => jenisLayanan; set => jenisLayanan = value; }

        public static List<NotaGasLiveryView> BacaData(string idUser)
        {
            List<NotaGasLiveryView> listData = new List<NotaGasLiveryView>();

            string sql =
                "SELECT n.NomorNota, n.WaktuTransaksiAkhir, r.MetodePembayaran, r.TotalHarga, n.Rating , r.JenisLayanan " +
                "FROM tnotagaslivery n " +
                "INNER JOIN trequestorder r ON n.IDRequestOrder = r.IDRequestOrder WHERE r.IdUser = " + idUser;

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            while (dr.Read())
            {
                NotaGasLiveryView tampung = new NotaGasLiveryView();

                tampung.NomorNota = dr.GetValue(0).ToString();
                tampung.TanggalTransaksi = dr.GetDateTime(1);
                tampung.MetodePembayaran = dr.GetValue(2).ToString();
                tampung.TotalHarga = double.Parse(dr.GetValue(3).ToString());
                tampung.Rating = double.Parse(dr.GetValue(4).ToString());
                tampung.JenisLayanan = dr.GetValue(5).ToString();

                listData.Add(tampung);
            }

            return listData;
        }
        public static List<NotaGasLiveryView> BacaTransaksiSemua(DateTime tglAwal, DateTime tglAkhir)
        {
            List<NotaGasLiveryView> listData = new List<NotaGasLiveryView>();

            string sql =
                "SELECT n.NomorNota, n.WaktuTransaksiAkhir, r.MetodePembayaran, " +
                "r.TotalHarga, n.Rating, r.JenisLayanan " +
                "FROM tnotagaslivery n " +
                "INNER JOIN trequestorder r ON n.IDRequestOrder = r.IDRequestOrder " +
                "WHERE n.WaktuTransaksiAkhir BETWEEN '" +
                tglAwal.ToString("yyyy-MM-dd HH:mm:ss") + "' AND '" +
                tglAkhir.ToString("yyyy-MM-dd HH:mm:ss") + "'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            while (dr.Read())
            {
                NotaGasLiveryView nota = new NotaGasLiveryView();
                nota.NomorNota = dr.GetValue(0).ToString();
                nota.TanggalTransaksi = dr.GetDateTime(1);
                nota.MetodePembayaran = dr.GetValue(2).ToString();
                nota.TotalHarga = double.Parse(dr.GetValue(3).ToString());
                nota.Rating = double.Parse(dr.GetValue(4).ToString());
                nota.JenisLayanan = dr.GetValue(5).ToString();

                listData.Add(nota);
            }

            dr.Close();
            return listData;
        }

    }
}
