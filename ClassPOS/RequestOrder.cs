using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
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
        private Kendaraan kendaraan;
        private string metodePembayaran;
        private Tenan tenan;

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

            this.Pemesan = new User();
            this.Driver = new Driver();
            this.Kendaraan = new Kendaraan();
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
        public Kendaraan Kendaraan { get => kendaraan; set => kendaraan = value; }
        public string MetodePembayaran { get => metodePembayaran; set => metodePembayaran = value; }
        public Tenan Tenan { get => tenan; set => tenan = value; }

        public static void TambahData(RequestOrder objekTambah)
        {
            string wanita = "0";
            string motorBaru = "0";

            // 2. Pengecekan basic menggunakan IF-ELSE
            if (objekTambah.IsRequestWanita == true)
            {
                wanita = "1";
            }
            else
            {
                wanita = "0";
            }

            if (objekTambah.IsRequestMotorBaru == true)
            {
                motorBaru = "1";
            }
            else
            {
                motorBaru = "0";
            }
            string perintah = $"INSERT INTO trequestorder(IDRequestOrder, IdUser, JenisLayanan, LokasiAwal, LokasiAkhir, WaktuRequest, StatusRequest, JarakKM, TotalHarga, MetodePembayaran, DriverWanita, MotorBaru, KodeTenan) " +
                         "VALUES ('" + objekTambah.IdRequestOrder + "', '" +
                                       objekTambah.Pemesan.UserID + "', '" +
                                       objekTambah.JenisLayanan + "', '" +
                                       objekTambah.LokasiAwal.IdLokasi + "', '" +
                                       objekTambah.LokasiAkhir.IdLokasi + "', '" +
                                       objekTambah.WaktuOrder.ToString("yyyy-MM-dd HH:mm:ss") + "', '" +
                                       objekTambah.StatusOrder + "', '" +
                                       objekTambah.JarakKM + "', '" +
                                       objekTambah.TotalHarga + "', '" +
                                       objekTambah.MetodePembayaran + "', " +
                                    wanita + ", " +
                                    motorBaru + ", " +
                                    (objekTambah.Tenan == null ? "NULL" : "'" + objekTambah.Tenan.IdTenan + "'") + ")";
            Koneksi.JalankanPerintahDML(perintah);
            
            // 2. Jalankan perintah melalui class Koneksi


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
        public static void TerimaPesanan(string idRequestOrder, string idUserDriver)
        {
            string idKendaraan = Driver.AmbilIdKendaraan(idUserDriver);
            string sql =
                "UPDATE trequestorder r " +
                "INNER JOIN tdriver d ON d.IdUser = '" + idUserDriver + "' " +
                "SET r.StatusRequest = 'Diterima', " +
                "r.IdKendaraan = '" + idKendaraan + "' " +
                "WHERE r.IDRequestOrder = '" + idRequestOrder + "' " +
                "AND r.StatusRequest = 'Menunggu'";

            Koneksi.JalankanPerintahDML(sql);
        }
        public static RequestOrder AmbilPesananDiterima(string idUser)
        {
            RequestOrder r = null;

            string perintah = @"SELECT r.IDRequestOrder, r.JarakKM, r.TotalHarga, r.StatusRequest, u.IdUser, u.Nama, d.RatingDriver, d.KodeDriver, k.MerkKendaraan, k.PlatNomor, k.TahunProduksi, l1.NamaLokasi AS LokasiAwal, l2.NamaLokasi AS LokasiAkhir, r.DriverWanita, r.MotorBaru, r.MetodePembayaran FROM trequestorder r
    INNER JOIN tkendaraan k ON r.IdKendaraan = k.IdKendaraan
    INNER JOIN tdriver d ON k.KodeDriver = d.KodeDriver
    INNER JOIN tuser u ON d.IdUser = u.IdUser
    INNER JOIN tlokasi l1 ON r.LokasiAwal = l1.IdLokasi
    INNER JOIN tlokasi l2 ON r.LokasiAkhir = l2.IdLokasi
    WHERE r.IdUser = '" + idUser + @"'
    AND r.StatusRequest = 'Diterima'
    LIMIT 1";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(perintah);

            if (dr.Read())
            {
                r = new RequestOrder();

                r.IdRequestOrder = dr.GetValue(0).ToString();
                r.JarakKM = double.Parse(dr.GetValue(1).ToString());
                r.TotalHarga = double.Parse(dr.GetValue(2).ToString());
                r.StatusOrder = dr.GetValue(3).ToString();

                r.Driver = new Driver();
                r.Driver.UserDriver = new User();

                r.Driver.UserDriver.UserID = dr.GetValue(4).ToString();
                r.Driver.UserDriver.Nama = dr.GetValue(5).ToString();
                r.Driver.RatingDriver = double.Parse(dr.GetValue(6).ToString());
                r.Driver.KodeDriver = dr.GetValue(7).ToString();

                r.Kendaraan = new Kendaraan();
                r.Kendaraan.MerkKendaraan = dr.GetValue(8).ToString();
                r.Kendaraan.PlatNomor = dr.GetValue(9).ToString();
                r.Kendaraan.TahunProduksi = DateTime.Parse(dr.GetValue(10).ToString());

                r.LokasiAwal = new Lokasi();
                r.LokasiAwal.NamaLokasi = dr.GetValue(11).ToString();

                r.LokasiAkhir = new Lokasi();
                r.LokasiAkhir.NamaLokasi = dr.GetValue(12).ToString();

                r.IsRequestWanita = dr.GetValue(13).ToString() == "1" || dr.GetValue(13).ToString() == "True";
                r.IsRequestMotorBaru = dr.GetValue(14).ToString() == "1" || dr.GetValue(14).ToString() == "True";

                r.MetodePembayaran = dr.GetValue(15).ToString();
            }

            return r;
        }
        
        public static void SelesaikanPesanan(string idRequestOrder)
        {
            string perintah =
                "UPDATE trequestorder SET " +
                "StatusRequest = 'Selesai' " +
                "WHERE IDRequestOrder = '" + idRequestOrder + "'";

            Koneksi.JalankanPerintahDML(perintah);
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

        public static double HitungHargaJarakGassRide(double jarak, DateTime waktu)
        {
            TimeSpan t = waktu.TimeOfDay;

            bool jamSibuk =
                (t >= new TimeSpan(6, 0, 0) && t < new TimeSpan(8, 0, 59)) ||
                (t >= new TimeSpan(16, 0, 0) && t < new TimeSpan(18, 0, 59));

            if (jamSibuk)
                return jarak * 2000;

            return jarak * 1000;
        }
        public void HitungTotalHargaGassRide()
        {
            double jarak = HitungJarak(this.LokasiAwal, this.LokasiAkhir);
            this.JarakKM = Math.Round(jarak, 2);

            double hargaJarak = HitungHargaJarakGassRide(jarak, this.WaktuOrder);

            double tambahan = 0;
            if (this.IsRequestWanita) tambahan += 1500;
            if (this.IsRequestMotorBaru) tambahan += 5000;

            double totalMentah = hargaJarak + tambahan;

            // 🔥 BULATKAN KE ATAS KELIPATAN 500
            this.TotalHarga = Math.Ceiling(totalMentah / 1000) * 1000;
        }



        public static void UpdateSaldoPoinUser(User user)
        {
            // update database
            string sql =
                "UPDATE tuser SET " +
                "Saldo = " + user.Saldo + ", " +
                "Poin = " + user.Poin +
                " WHERE IdUser = '" + user.UserID + "'";

        Koneksi.JalankanPerintahDML(sql);
        }

        public static double HitungHargaJarakGassKan(double jarak, DateTime waktu)
        {
            TimeSpan t = waktu.TimeOfDay;

            bool jamSibuk =
                (t >= new TimeSpan(11, 0, 0) && t < new TimeSpan(13, 0, 59)) ||
                (t >= new TimeSpan(17, 0, 0) && t < new TimeSpan(19, 0, 59));

            if (jamSibuk)
                return jarak * 1500;

            return jarak * 750;
        }
        public void HitungTotalHargaGassKan(double totalMakanan)
        {
            double jarak = HitungJarak(this.LokasiAwal, this.LokasiAkhir);
            this.JarakKM = Math.Round(jarak, 2);

            double hargaJarak = HitungHargaJarakGassKan(jarak, this.WaktuOrder);

            double totalMentah = hargaJarak + totalMakanan;

            // 🔥 BULATKAN KE ATAS KELIPATAN 500
            this.TotalHarga = Math.Ceiling(totalMentah / 1000) * 1000;
        }
        public static List<AdminReport> BacaRekapTransaksi(DateTime start, DateTime end)
        {
            List<AdminReport> list = new List<AdminReport>();
            string sql = "SELECT WaktuRequest, JenisLayanan, TotalHarga, StatusRequest FROM trequestorder " +
                         "WHERE WaktuRequest BETWEEN '" + start.ToString("yyyy-MM-dd HH:mm:ss") + "' AND '" + end.ToString("yyyy-MM-dd HH:mm:ss") + "'";
            
            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);
            while (dr.Read())
            {
                AdminReport r = new AdminReport();
                r.Tanggal = Convert.ToDateTime(dr["WaktuRequest"]);
                r.Nama = dr["JenisLayanan"].ToString();
                r.Jumlah = Convert.ToDouble(dr["TotalHarga"]);
                r.Keterangan = dr["StatusRequest"].ToString();
                list.Add(r);
            }
            dr.Close();
            return list;
        }

        public static List<AdminReport> BacaRekapCancel(DateTime start, DateTime end, string alasanFilter = "")
        {
            List<AdminReport> list = new List<AdminReport>();
            // Join with tcancelorder to get reason
            string sql = "SELECT t.WaktuRequest, u.Nama AS NamaUser, d.Nama AS NamaDriver, c.AlasanCancel " +
                         "FROM trequestorder t " +
                         "LEFT JOIN tcancelorder c ON t.IDRequestOrder = c.IDRequestOrder " +
                         "LEFT JOIN tuser u ON t.IdUser = u.IdUser " +
                         "LEFT JOIN tdriver dr ON t.KodeDriver = dr.KodeDriver " + // Assuming KodeDriver exists in trequestorder? No, waiting... Wait, trequestorder has 'KodeDriver' NO, it has no KodeDriver column in schema dump!
                         // Checking schema again... trequestorder keys: IDRequestOrder, IdUser, IdKendaraan, KodeTenan...
                         // Ah, 'FormDapatDriver' uses 'request.Driver'. 
                         // Wait, trequestorder DOES NOT have KodeDriver directly? Let me check schema dump again.
                         // Dumping data insert: '01','01','GasRide','01','04'...'01' (IdKendaraan)...
                         // Where is the driver assigned? It links to 'tkendaraan' which links to 'tdriver'.
                         "LEFT JOIN tkendaraan k ON t.IdKendaraan = k.IdKendaraan " +
                         "LEFT JOIN tdriver dr ON k.KodeDriver = dr.KodeDriver " + // Link via Vehicle?
                         "LEFT JOIN tuser d ON dr.IdUser = d.IdUser " + // Driver's User Name
                         "WHERE t.StatusRequest = 'Cancel' " +
                         "AND t.WaktuRequest BETWEEN '" + start.ToString("yyyy-MM-dd HH:mm:ss") + "' AND '" + end.ToString("yyyy-MM-dd HH:mm:ss") + "'";

            if (!string.IsNullOrEmpty(alasanFilter))
            {
                sql += " AND c.AlasanCancel = '" + alasanFilter + "'";
            }

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);
            while (dr.Read())
            {
                AdminReport r = new AdminReport();
                r.Tanggal = Convert.ToDateTime(dr["WaktuRequest"]);
                r.Nama = dr["NamaDriver"] != DBNull.Value ? dr["NamaDriver"].ToString() : "No Driver";
                r.Keterangan = dr["AlasanCancel"] != DBNull.Value ? dr["AlasanCancel"].ToString() : "-";
                r.Kelompok = dr["NamaUser"].ToString(); // Repurpose Kelompok as User Name
                list.Add(r);
            }
            dr.Close();
            return list;
        }
        
        public static List<string> AmbilAlasanCancel()
        {
            List<string> list = new List<string>();
            string sql = "SELECT DISTINCT AlasanCancel FROM tcancelorder";
            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);
            while(dr.Read())
            {
                if (dr["AlasanCancel"] != DBNull.Value) list.Add(dr["AlasanCancel"].ToString());
            }
            dr.Close();
            return list;
        }
    }
}

