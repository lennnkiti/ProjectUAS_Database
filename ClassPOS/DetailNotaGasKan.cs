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
        // === PROPERTIES SESUAI FIELD DATABASE ===
        private string idDetailNotaGasKan; // Primary Key
        private NotaGasLivery nota;        // Mewakili NomorNota
        private MenuMakanan menu;          // Mewakili KodeMenu
        private int jumlah;
        private double hargaSatuan;
        private double subTotal;           // Field baru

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


        // === METHOD SIMPAN KE DATABASE (INSERT) ===
        public static void TambahDetail(string nomorNota, List<DetailNotaGasKan> listBarang)
        {
            foreach (DetailNotaGasKan item in listBarang)
            {
                // Hitung Subtotal biar data akurat sebelum masuk DB
                double hitungSubTotal = item.Jumlah * item.HargaSatuan;

                // QUERY INSERT
                // Note: IDDetailNotaGasKan tidak saya masukkan di INSERT, 
                // karena biasanya untuk detail transaksi pakai Auto_Increment di database.
                // Kalau ID-nya manual string, kabari ya!

                string sql = string.Format(
                    "INSERT INTO tdetailnotagaskan (KodeMenu, NomorNota, Jumlah, HargaSatuan, SubTotal) " +
                    "VALUES ('{0}', '{1}', {2}, {3}, {4})",
                    item.Menu.IdMenu,   // KodeMenu
                    nomorNota,          // NomorNota
                    item.Jumlah,        // Jumlah
                    item.HargaSatuan.ToString(System.Globalization.CultureInfo.InvariantCulture), // HargaSatuan
                    hitungSubTotal.ToString(System.Globalization.CultureInfo.InvariantCulture)    // SubTotal
                );

                Koneksi.JalankanPerintahDML(sql);
            }
        }

        // === METHOD TAMPIL DATA (SELECT) ===
        public static DataTable BacaDataUntukGrid(string nomorNota)
        {
            // Kita SELECT field yang kamu minta, tapi kita JOIN ke tabel Menu 
            // supaya yang muncul Nama Menu-nya (bukan kodenya doang), biar user enak bacanya.

            string sql = @"
                SELECT 
                    d.IDDetailNotaGasKan AS 'ID Detail',
                    m.NamaMenu AS 'Menu', 
                    d.Jumlah AS 'Qty', 
                    d.HargaSatuan AS 'Harga', 
                    d.SubTotal AS 'SubTotal'
                FROM tdetailnotagaskan d
                INNER JOIN tmenu m ON d.KodeMenu = m.KodeMenu
                WHERE d.NomorNota = '" + nomorNota + "'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);
            DataTable dt = new DataTable();
            dt.Load(dr);
            return dt;
        }
    }
}