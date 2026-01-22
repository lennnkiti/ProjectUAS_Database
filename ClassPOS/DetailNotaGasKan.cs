using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class DetailNotaGasKan
    {
        private RequestOrder request;
        private NotaGasLivery nota;
        private MenuMakanan menu;
        private int jumlah;
        private double hargaSatuan;

        public DetailNotaGasKan()
        {
            this.Request = new RequestOrder();
            this.Nota = new NotaGasLivery();
            this.Menu = new MenuMakanan();
            this.Jumlah = 0;
            this.HargaSatuan = 0;
        }

        public DetailNotaGasKan(RequestOrder request, NotaGasLivery nota, MenuMakanan menu, int jumlah, double hargaSatuan)
        {
            this.Request = request;
            this.Nota = nota;
            this.Menu = menu;
            this.Jumlah = jumlah;
            this.HargaSatuan = hargaSatuan;
        }

        public RequestOrder Request { get => request; set => request = value; }
        public NotaGasLivery Nota { get => nota; set => nota = value; }
        public MenuMakanan Menu { get => menu; set => menu = value; }
        public int Jumlah { get => jumlah; set => jumlah = value; }
        public double HargaSatuan { get => hargaSatuan; set => hargaSatuan = value; }
    }
}
