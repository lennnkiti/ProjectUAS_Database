using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class DetailPesanan
    {
        private string kodeMenu;
        private string namaMenu;
        private double hargaMenu;
        private int jumlahPesan;

        public DetailPesanan()
        { 
            this.KodeMenu = "";
            this.NamaMenu = "";
            this.HargaMenu = 0;
            this.JumlahPesan = 0;
        }

        public DetailPesanan(string kodeMenu, string namaMenu, double hargaMenu, int jumlahPesan)
        {
            this.KodeMenu = kodeMenu;
            this.NamaMenu = namaMenu;
            this.HargaMenu = hargaMenu;
            this.JumlahPesan = jumlahPesan;
        }

        public string KodeMenu { get => kodeMenu; set => kodeMenu = value; }
        public string NamaMenu { get => namaMenu; set => namaMenu = value; }
        public double HargaMenu { get => hargaMenu; set => hargaMenu = value; }
        public int JumlahPesan { get => jumlahPesan; set => jumlahPesan = value; }

        public double Subtotal
        {
            get { return HargaMenu * JumlahPesan; }
        }

        public static void TambahPesanan(List<DetailPesanan> list, string kode, string nama, double harga, int jumlah)
        {
            bool ditemukan = false;
            // Pengecekan agar tidak ada menu yang double di keranjang
            foreach (DetailPesanan item in list)
            {
                if (item.KodeMenu == kode)
                {
                    item.JumlahPesan += jumlah;
                    ditemukan = true;
                    break;
                }
            }

            if (!ditemukan)
            {
                DetailPesanan baru = new DetailPesanan(kode, nama, harga, jumlah);
                list.Add(baru);
            }
        }

        public static double HitungTotalSubtotal(List<DetailPesanan> list)
        {
            double total = 0;
            foreach (DetailPesanan p in list)
            {
                total += p.Subtotal;
            }
            return total;
        }
    }
}
