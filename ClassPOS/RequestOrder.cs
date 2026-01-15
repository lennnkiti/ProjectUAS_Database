using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class RequestOrder
    {
        private string idRequestOrder;
        private User pemesan;
        private string jenisLayanan;
        private Driver driver;

        private Lokasi lokasiAwal;
        private Lokasi lokasiAkhir;

        private DateTime waktuOrder;
        private string statusOrder;

        private double jarakKM;
        private double totalHarga;

        private bool isRequestWanita;
        private bool isRequestMotorBaru;

        // Jangan lupa buat Property-nya (Getter/Setter)
        public RequestOrder()
        {
            this.IdRequestOrder = "";
            this.Pemesan = new User();
            this.JenisLayanan = "";
            this.LokasiAwal = new Lokasi();
            this.LokasiAkhir = new Lokasi();
            this.WaktuOrder = DateTime.Now;
            this.StatusOrder = "";
        }

        public RequestOrder(string idRequestOrder, User pemesan, string jenisLayanan, Lokasi lokasiAwal, Lokasi lokasiAkhir, DateTime waktuOrder, string statusOrder)
        {
            this.IdRequestOrder = idRequestOrder;
            this.Pemesan = pemesan;
            this.JenisLayanan = jenisLayanan;
            this.LokasiAwal = lokasiAwal;
            this.LokasiAkhir = lokasiAkhir;
            this.WaktuOrder = waktuOrder;
            this.StatusOrder = statusOrder;
        }

        public string IdRequestOrder { get => idRequestOrder; set => idRequestOrder = value; }
        public User Pemesan { get => pemesan; set => pemesan = value; }
        public string JenisLayanan { get => jenisLayanan; set => jenisLayanan = value; }
        public Lokasi LokasiAwal { get => lokasiAwal; set => lokasiAwal = value; }
        public Lokasi LokasiAkhir { get => lokasiAkhir; set => lokasiAkhir = value; }
        public DateTime WaktuOrder { get => waktuOrder; set => waktuOrder = value; }
        public string StatusOrder { get => statusOrder; set => statusOrder = value; }
        public double JarakKM { get => jarakKM; set => jarakKM = value; }
        public double TotalHarga { get => totalHarga; set => totalHarga = value; }
        public bool IsRequestWanita { get => isRequestWanita; set => isRequestWanita = value; }
        public bool IsRequestMotorBaru { get => isRequestMotorBaru; set => isRequestMotorBaru = value; }
        public Driver Driver { get => driver; set => driver = value; }

        public static void TambahData(RequestOrder objekTambah)
        {
            // 1. Susun perintah SQL
            // Sesuaikan nama kolom dengan tabel trequestorder di database-mu
            string perintah = $"INSERT INTO trequestorder(IDRequestOrder, IdUser, JenisLayanan, LokasiAwal, LokasiAkhir, WaktuRequest, StatusRequest, JarakKM, TotalHarga) " +
                         "VALUES ('" + objekTambah.IdRequestOrder + "', '" +
                                       objekTambah.Pemesan.UserID + "', '" +
                                       objekTambah.JenisLayanan + "', '" +
                                       objekTambah.LokasiAwal.IdLokasi + "', '" +
                                       objekTambah.LokasiAkhir.IdLokasi + "', '" +
                                       objekTambah.WaktuOrder.ToString("yyyy-MM-dd HH:mm:ss") + "', '" +
                                       objekTambah.StatusOrder + "', '" +
                                       objekTambah.JarakKM + "', '" +
                                       objekTambah.TotalHarga + "')";

            // 2. Jalankan perintah melalui class Koneksi
            Koneksi.JalankanPerintahDML(perintah);

            // Catatan: Jika kamu menambahkan kolom request khusus (Wanita/Motor Baru) 
            // di tabel database, jangan lupa masukkan juga ke query di atas.
        }

        public static string GenerateIdRequestOrder()
        {
            string id = "01";

            string sql = "SELECT MAX(IdRequestOrder) FROM trequestorder";
            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            if (dr.Read() && dr[0] != DBNull.Value)
            {
                int nomor = int.Parse(dr.GetString(0));
                nomor++;

                id = nomor.ToString("D2"); // D2 = 01, 02, 03
            }

            return id;
        }

        public double HitungJarak()
        {
            double dX = LokasiAkhir.Longitude - LokasiAwal.Longitude;
            double dY = LokasiAkhir.Latitude - LokasiAwal.Latitude;
            return Math.Sqrt(Math.Pow(dX, 2) + Math.Pow(dY, 2));
        }
        public static double HitungJarak(Lokasi a, Lokasi b)
        {
            double R = 6371;
            double dLat = (b.Latitude - a.Latitude) * Math.PI / 180;
            double dLon = (b.Longitude - a.Longitude) * Math.PI / 180;

            double lat1 = a.Latitude * Math.PI / 180;
            double lat2 = b.Latitude * Math.PI / 180;

            double h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1) * Math.Cos(lat2) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Asin(Math.Sqrt(h));
            return R * c;
        }

        public static double HitungHargaJarak(double jarak, DateTime waktu)
        {
            int jam = waktu.Hour;

            if ((jam >= 6 && jam <= 8) || (jam >= 16 && jam <= 18))
                return jarak * 2000;
            else
                return jarak * 1000;
        }
    }
}
