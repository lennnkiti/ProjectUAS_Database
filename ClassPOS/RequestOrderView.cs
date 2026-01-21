using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class RequestOrderView
    {
        private string idUser;
        private string namaPemesan;
        private string lokasiAwal;
        private string lokasiAkhir;
        private string idRequestOrder;
        private DateTime waktuRequest;
        private double totalHarga;
        private string metodePembayaran;

        public RequestOrderView()
        {
            this.IdUser = "";
            this.NamaPemesan = "";
            this.LokasiAwal = "";
            this.LokasiAkhir = "";
            this.IdRequestOrder = "";
            this.TotalHarga = 0;
            this.MetodePembayaran = "";
        }
        public RequestOrderView(string idUser, string namaPemesan, string lokasiAwal, string lokasiAkhir, string idRequestOrder, double totalHarga, string metodePembayaran)
        {
            this.IdUser = idUser;
            this.NamaPemesan = namaPemesan;
            this.LokasiAwal = lokasiAwal;
            this.LokasiAkhir = lokasiAkhir;
            this.IdRequestOrder = idRequestOrder;
            this.TotalHarga = totalHarga;
            this.MetodePembayaran = metodePembayaran;
        }

        public string IdUser { get => idUser; set => idUser = value; }
        public string NamaPemesan { get => namaPemesan; set => namaPemesan = value; }
        public string LokasiAwal { get => lokasiAwal; set => lokasiAwal = value; }
        public string LokasiAkhir { get => lokasiAkhir; set => lokasiAkhir = value; }
        public string IdRequestOrder { get => idRequestOrder; set => idRequestOrder = value; }
        public double TotalHarga { get => totalHarga; set => totalHarga = value; }
        public DateTime WaktuRequest { get => waktuRequest; set => waktuRequest = value; }
        public string MetodePembayaran { get => metodePembayaran; set => metodePembayaran = value; }

        public static List<RequestOrderView> BacaData()
        {
            List<RequestOrderView> listHasil = new List<RequestOrderView>();

            string perintah = $"SELECT u.IdUser, u.Nama, l1.NamaLokasi, l2.NamaLokasi, r.IdRequestOrder, r.TotalHarga, r.WaktuRequest, r.MetodePembayaran FROM tuser u " +
                $" INNER JOIN trequestorder r ON r.IdUser = u.IdUser" +
                $" INNER JOIN tlokasi l1 ON r.LokasiAwal = l1.IdLokasi" +
                $" INNER JOIN tlokasi l2 ON r.LokasiAkhir = l2.IdLokasi" +
                $" WHERE r.StatusRequest = 'Menunggu'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(perintah);

            while (dr.Read())
            {
                RequestOrderView tampung = new RequestOrderView();
                
                tampung.idUser = dr.GetValue(0).ToString();
                tampung.NamaPemesan = dr.GetValue(1).ToString();
                tampung.LokasiAwal = dr.GetValue(2).ToString();
                tampung.LokasiAkhir = dr.GetValue(3).ToString();
                tampung.IdRequestOrder = dr.GetValue(4).ToString();
                tampung.TotalHarga = double.Parse(dr.GetValue(5).ToString());
                tampung.WaktuRequest = DateTime.Parse(dr.GetValue(6).ToString());
                tampung.MetodePembayaran = dr.GetValue(7).ToString();
                listHasil.Add(tampung);
            }
            return listHasil;
        }
        public static List<RequestOrderView> BacaDataUser(string idUser)
        {
            List<RequestOrderView> listHasil = new List<RequestOrderView>();

            string perintah = $"SELECT u.IdUser, u.Nama, l1.NamaLokasi, l2.NamaLokasi, r.IdRequestOrder, r.TotalHarga, r.WaktuRequest, r.MetodePembayaran FROM tuser u " +
                $" INNER JOIN trequestorder r ON r.IdUser = u.IdUser" +
                $" INNER JOIN tlokasi l1 ON r.LokasiAwal = l1.IdLokasi" +
                $" INNER JOIN tlokasi l2 ON r.LokasiAkhir = l2.IdLokasi" +
                $" WHERE r.StatusRequest = 'Menunggu' AND u.IdUser = '" + idUser + "'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(perintah);

            while (dr.Read())
            {
                RequestOrderView tampung = new RequestOrderView();

                tampung.idUser = dr.GetValue(0).ToString();
                tampung.NamaPemesan = dr.GetValue(1).ToString();
                tampung.LokasiAwal = dr.GetValue(2).ToString();
                tampung.LokasiAkhir = dr.GetValue(3).ToString();
                tampung.IdRequestOrder = dr.GetValue(4).ToString();
                tampung.TotalHarga = double.Parse(dr.GetValue(5).ToString());
                tampung.WaktuRequest = DateTime.Parse(dr.GetValue(6).ToString());
                tampung.MetodePembayaran = dr.GetValue(7).ToString();
                listHasil.Add(tampung);
            }
            return listHasil;
        }
        public static void TerimaPesanan(string idRequestOrder, string idUserDriver)
        {
            string idKendaraan = Kendaraan.AmbilIdKendaraanByIdUser(idUserDriver);

            string sql =
                "UPDATE trequestorder SET " +
                "StatusRequest = 'Diterima', " +
                "IdKendaraan = '" + idKendaraan + "' " +
                "WHERE IDRequestOrder = '" + idRequestOrder + "' " +
                "AND StatusRequest = 'Menunggu'";

            Koneksi.JalankanPerintahDML(sql);
        }




    }
}
