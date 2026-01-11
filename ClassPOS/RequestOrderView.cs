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
        private string namaPemesan;
        private string lokasiAwal;
        private string lokasiAkhir;
        private double totalHarga;

        public RequestOrderView()
        {
            this.NamaPemesan = "";
            this.LokasiAwal = "";
            this.LokasiAkhir = "";
            this.TotalHarga = 0;
        }
        public RequestOrderView(string namaPemesan, string lokasiAwal, string lokasiAkhir, double totalHarga)
        {
            this.NamaPemesan = namaPemesan;
            this.LokasiAwal = lokasiAwal;
            this.LokasiAkhir = lokasiAkhir;
            this.TotalHarga = totalHarga;
        }

        public string NamaPemesan { get => namaPemesan; set => namaPemesan = value; }
        public string LokasiAwal { get => lokasiAwal; set => lokasiAwal = value; }
        public string LokasiAkhir { get => lokasiAkhir; set => lokasiAkhir = value; }
        public double TotalHarga { get => totalHarga; set => totalHarga = value; }

        public static List<RequestOrderView> BacaData()
        {
            List<RequestOrderView> listHasil = new List<RequestOrderView>();

            string perintah = $"SELECT u.Nama, l1.NamaLokasi, l2.NamaLokasi, r.TotalHarga FROM tuser u " +
                $" INNER JOIN trequestorder r ON r.IdUser = u.IdUser" +
                $" INNER JOIN tlokasi l1 ON r.LokasiAwal = l1.IdLokasi" +
                $" INNER JOIN tlokasi l2 ON r.LokasiAkhir = l2.IdLokasi" +
                $" WHERE r.StatusRequest = 'Menunggu'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(perintah);

            while (dr.Read())
            {
                listHasil.Add(new RequestOrderView
                {
                    NamaPemesan = dr.GetString(0),
                    LokasiAwal = dr.GetString(1),
                    LokasiAkhir = dr.GetString(2),
                    TotalHarga = dr.GetDouble(3)
                });
            }

            dr.Close();
            return listHasil;
        }

    }
}
