using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class RiwayatGassMon
    {
        public DateTime Waktu { get; set; }
        public string JenisTransaksi { get; set; }
        public string Keterangan { get; set; }
        public double NominalMasuk { get; set; }
        public double NominalKeluar { get; set; }

        public RiwayatGassMon()
        {
            Waktu = DateTime.Now;
            JenisTransaksi = "";
            Keterangan = "";
            NominalMasuk = 0;
            NominalKeluar = 0;
        }

        public static List<RiwayatGassMon> BacaData(string idUser)
        {
            List<RiwayatGassMon> listRiwayat = new List<RiwayatGassMon>();
            string sql = "";
            
            // Query for Top Up (Income)
            sql += "SELECT WaktuTopUp AS Waktu, 'Top Up' AS JenisTransaksi, MetodeBayar AS Keterangan, UangMasuk AS NominalMasuk, 0 AS NominalKeluar " +
                   "FROM thistorytopup WHERE IdUser = '" + idUser + "' ";
            
            sql += "UNION ALL ";

            // Query for Payments (Expense)
            // Note: TotalHarga is the expense.
            sql += "SELECT WaktuRequest AS Waktu, 'Pembayaran' AS JenisTransaksi, JenisLayanan AS Keterangan, 0 AS NominalMasuk, TotalHarga AS NominalKeluar " +
                   "FROM trequestorder WHERE IdUser = '" + idUser + "' AND MetodePembayaran = 'GasMon' ";

            sql += "ORDER BY Waktu DESC";

            try
            {
                MySqlDataReader hasil = Koneksi.JalankanPerintahQuery(sql);
                while (hasil.Read())
                {
                    RiwayatGassMon riwayat = new RiwayatGassMon();
                    riwayat.Waktu = hasil.GetDateTime("Waktu");
                    riwayat.JenisTransaksi = hasil.GetString("JenisTransaksi");
                    riwayat.Keterangan = hasil.GetString("Keterangan");
                    riwayat.NominalMasuk = hasil.GetDouble("NominalMasuk");
                    riwayat.NominalKeluar = hasil.GetDouble("NominalKeluar");
                    listRiwayat.Add(riwayat);
                }
            }
            catch (Exception ex)
            {
               throw new Exception("Gagal mengambil riwayat transaksi: " + ex.Message);
            }

            return listRiwayat;
        }
    }
}
