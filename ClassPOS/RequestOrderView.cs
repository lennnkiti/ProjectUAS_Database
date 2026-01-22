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
        private string jenisLayanan;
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
            this.JenisLayanan = "";
        }
        public RequestOrderView(string idUser, string namaPemesan, string lokasiAwal, string lokasiAkhir, string idRequestOrder, double totalHarga, string metodePembayaran, string jenisLayanan)
        {
            this.IdUser = idUser;
            this.NamaPemesan = namaPemesan;
            this.LokasiAwal = lokasiAwal;
            this.LokasiAkhir = lokasiAkhir;
            this.IdRequestOrder = idRequestOrder;
            this.TotalHarga = totalHarga;
            this.MetodePembayaran = metodePembayaran;
            this.JenisLayanan = jenisLayanan;
        }

        public string IdUser { get => idUser; set => idUser = value; }
        public string NamaPemesan { get => namaPemesan; set => namaPemesan = value; }
        public string LokasiAwal { get => lokasiAwal; set => lokasiAwal = value; }
        public string LokasiAkhir { get => lokasiAkhir; set => lokasiAkhir = value; }
        public string IdRequestOrder { get => idRequestOrder; set => idRequestOrder = value; }
        public double TotalHarga { get => totalHarga; set => totalHarga = value; }
        public DateTime WaktuRequest { get => waktuRequest; set => waktuRequest = value; }
        public string MetodePembayaran { get => metodePembayaran; set => metodePembayaran = value; }
        public string JenisLayanan { get => jenisLayanan; set => jenisLayanan = value; }

        public static List<RequestOrderView> BacaData()
        {
            List<RequestOrderView> listHasil = new List<RequestOrderView>();

            string perintah = $"SELECT u.IdUser, u.Nama, l1.NamaLokasi, l2.NamaLokasi, r.IdRequestOrder, r.TotalHarga, r.WaktuRequest, r.MetodePembayaran, r.JenisLayanan FROM tuser u " +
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
                tampung.JenisLayanan = dr.GetValue(8).ToString();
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

        // Update method BacaData di class RequestOrderView
        public static List<RequestOrderView> BacaData(User driverLogin)
        {
            List<RequestOrderView> listHasil = new List<RequestOrderView>();

            // 1. Ambil status kualifikasi driver
            bool isWanita = (driverLogin.Gender.ToLower() == "wanita");
            bool isMotorBaru = Kendaraan.IsMotorBaru(driverLogin.UserID);

            // 2. Bangun Query Dasar
            string perintah = "SELECT u.IdUser, u.Nama, l1.NamaLokasi, l2.NamaLokasi, r.IdRequestOrder, r.TotalHarga, r.WaktuRequest, r.MetodePembayaran, r.JenisLayanan " +
                              "FROM tuser u " +
                              "INNER JOIN trequestorder r ON r.IdUser = u.IdUser " +
                              "INNER JOIN tlokasi l1 ON r.LokasiAwal = l1.IdLokasi " +
                              "INNER JOIN tlokasi l2 ON r.LokasiAkhir = l2.IdLokasi " +
                              "WHERE r.StatusRequest = 'Menunggu'";

            // 3. LOGIKA FILTER (PENTING):
            // Jika driver PRIA, maka r.DriverWanita HARUS 0 (Hanya order umum)
            if (!isWanita)
            {
                perintah += " AND r.DriverWanita = 0";
            }

            // Jika motor driver LAMA (bukan baru), maka r.MotorBaru HARUS 0 (Hanya order motor biasa)
            if (!isMotorBaru)
            {
                perintah += " AND r.MotorBaru = 0";
            }

            // CATATAN: Jika driver adalah WANITA dan punya MOTOR BARU, 
            // kedua 'if' di atas dilewati, sehingga query akan menampilkan SEMUA order (DW=0/1, MB=0/1).
            // Ini menangani kasus "Dua-duanya True" karena order (DW=1, MB=1) akan muncul bagi driver ini.

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(perintah);
            while (dr.Read())
            {
                RequestOrderView tampung = new RequestOrderView();
                tampung.IdUser = dr.GetValue(0).ToString();
                tampung.NamaPemesan = dr.GetValue(1).ToString();
                tampung.LokasiAwal = dr.GetValue(2).ToString();
                tampung.LokasiAkhir = dr.GetValue(3).ToString();
                tampung.IdRequestOrder = dr.GetValue(4).ToString();
                tampung.TotalHarga = double.Parse(dr.GetValue(5).ToString());
                tampung.WaktuRequest = DateTime.Parse(dr.GetValue(6).ToString());
                tampung.MetodePembayaran = dr.GetValue(7).ToString();
                tampung.JenisLayanan = dr.GetValue(8).ToString();
                listHasil.Add(tampung);
            }
            return listHasil;
        }


    }
}
