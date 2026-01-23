using System;
using System.Collections.Generic;
using System.Data; // Wajib ada buat DataTable
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class DetailNotaGasKan
    {
        private string idDetailNotaGasKan; 
        private NotaGasLivery nota;       
        private MenuMakanan menu;         
        private int jumlah;
        private double hargaSatuan;
        private double subTotal;
        private string namaMenu; 

        public DetailNotaGasKan()
        {
            this.IdDetailNotaGasKan = "";
            this.Nota = new NotaGasLivery();
            this.Menu = new MenuMakanan();
            this.Jumlah = 0;
            this.HargaSatuan = 0;
            this.SubTotal = 0;
        }

        public DetailNotaGasKan(string idDetail, NotaGasLivery nota, MenuMakanan menu, int jumlah, double hargaSatuan)
        {
            this.IdDetailNotaGasKan = idDetail;
            this.Nota = nota;
            this.Menu = menu;
            this.Jumlah = jumlah;
            this.HargaSatuan = hargaSatuan;
            // SubTotal otomatis dihitung saat object dibuat
            this.SubTotal = jumlah * hargaSatuan;
        }

        public string IdDetailNotaGasKan { get => idDetailNotaGasKan; set => idDetailNotaGasKan = value; }
        public NotaGasLivery Nota { get => nota; set => nota = value; }
        public MenuMakanan Menu { get => menu; set => menu = value; }
        public int Jumlah { get => jumlah; set => jumlah = value; }
        public double HargaSatuan { get => hargaSatuan; set => hargaSatuan = value; }
        public double SubTotal { get => subTotal; set => subTotal = value; }
        public string NamaMenu { get => namaMenu; set => namaMenu = value; }


        public static List<DetailNotaGasKan> BacaDetail(string nomorNota)
        {
            List<DetailNotaGasKan> listHasil = new List<DetailNotaGasKan>();

            // Query JOIN untuk mendapatkan NamaMenu dari tmenu sesuai nomor nota
            string perintah = "SELECT m.NamaMenu, d.Jumlah, d.HargaSatuan, d.SubTotal " +
                              "FROM `mydb`.`tdetailnotagaskan` d " +
                              "INNER JOIN `mydb`.`tmenu` m ON d.KodeMenu = m.KodeMenu " +
                              "WHERE d.NomorNota = '" + nomorNota + "';";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(perintah);

            while (dr.Read())
            {
                DetailNotaGasKan detail = new DetailNotaGasKan();
                detail.NamaMenu = dr.GetValue(0).ToString();
                detail.Jumlah = int.Parse(dr.GetValue(1).ToString());
                detail.HargaSatuan = double.Parse(dr.GetValue(2).ToString());
                detail.SubTotal = double.Parse(dr.GetValue(3).ToString());
                listHasil.Add(detail);
            }
            dr.Close();
            return listHasil;
        }

        public static void TambahDetail(string nomorNota, List<DetailNotaGasKan> listBarang)
        {
            int counter = 1;
            foreach (DetailNotaGasKan item in listBarang)
            {
                // Hitung Subtotal
                double hitungSubTotal = item.Jumlah * item.HargaSatuan;

                // Buat ID unik untuk IDDetailNotaGasKan (varchar 45)
                string idDetail = nomorNota + DateTime.Now.ToString("HHmmss") + counter.ToString("D2");

                // Format query sesuai permintaan (string interpolation + backticks)
                string perintah = $"INSERT INTO `mydb`.`tdetailnotagaskan` (`IDDetailNotaGasKan`, `KodeMenu`, `NomorNota`, `Jumlah`, `HargaSatuan`, `SubTotal`) " +
                                  $"VALUES('{idDetail}', '{item.Menu.IdMenu}', '{nomorNota}', '{item.Jumlah}', " +
                                  $"'{item.HargaSatuan.ToString(System.Globalization.CultureInfo.InvariantCulture)}', " +
                                  $"'{hitungSubTotal.ToString(System.Globalization.CultureInfo.InvariantCulture)}');";

                Koneksi.JalankanPerintahDML(perintah);
                counter++;
            }
        }
    }
}