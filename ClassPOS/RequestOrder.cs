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

        private Lokasi lokasiAwal;
        private Lokasi lokasiAkhir;

        private DateTime waktuOrder;
        private string statusOrder;

        // Tambahkan ini di dalam class RequestOrder
        private bool isRequestWanita; // Khusus Gass-ride [cite: 8]
        private bool isRequestMotorBaru; // Khusus Gass-ride [cite: 9]

        private double jarakKM;
        private double totalHarga;

        private string metodeBayar;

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
        public bool IsRequestWanita { get => isRequestWanita; set => isRequestWanita = value; }
        public bool IsRequestMotorBaru { get => isRequestMotorBaru; set => isRequestMotorBaru = value; }
        public double JarakKM { get => jarakKM; set => jarakKM = value; }
        public double TotalHarga { get => totalHarga; set => totalHarga = value; }
        public string MetodeBayar { get => metodeBayar; set => metodeBayar = value; }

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

        public double HitungOngkosGasRide()
        {
            double jarak = HitungJarak();
            double hargaPerKm = 1000;
            int jam = WaktuOrder.Hour;

            // Cek Jam Sibuk (06-08 atau 16-18)
            if ((jam >= 6 && jam <= 8) || (jam >= 16 && jam <= 18))
            {
                hargaPerKm = 2000;
            }

            double total = jarak * hargaPerKm;

            // Tambah biaya request khusus
            if (IsRequestWanita) total += 1500;
            if (IsRequestMotorBaru) total += 5000;

            return total;
        }

        
    }
}
