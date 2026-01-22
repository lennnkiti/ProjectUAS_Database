using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class MenuMakanan
    {
        private string idMenu;
        private string namaMenu;
        private double hargaMenu;
        private string deskripsiMenu;
        private Tenan tenan;
        private string statusMenu;
        private string idTenan;

        public MenuMakanan()
        {
            this.IdMenu = "";
            this.NamaMenu = "";
            this.HargaMenu = 0;
        }
        public MenuMakanan(string idMenu, string namaMenu, double hargaMenu, string deskripsiMenu, string statusMenu, string idTenan)
        {
            this.IdMenu = idMenu;
            this.NamaMenu = namaMenu;
            this.HargaMenu = hargaMenu;
            this.DeskripsiMenu = deskripsiMenu;
            this.StatusMenu = statusMenu;
            this.IdTenan = idTenan;
        }
        public string IdMenu { get; set; }
        public string NamaMenu { get => namaMenu; set => namaMenu = value; }
        public double HargaMenu { get => hargaMenu; set => hargaMenu = value; }
        public Tenan Tenan { get => tenan; set => tenan = value; }
        public string DeskripsiMenu { get => deskripsiMenu; set => deskripsiMenu = value; }
        public string StatusMenu { get => statusMenu; set => statusMenu = value; }
        public string IdTenan { get => idTenan; set => idTenan = value; }

        public static List<MenuMakanan> BacaData(string idTenan)
        {
            List<MenuMakanan> listHasil = new List<MenuMakanan>();
            // Tambahkan KodeTenan ke dalam SELECT
            string perintah = "select kodemenu, namamenu, hargamenu, deskripsimenu, statusmenu, KodeTenan from tmenu where KodeTenan = '" + idTenan + "'";

            MySqlDataReader drHasil = Koneksi.JalankanPerintahSelect(perintah);
            while (drHasil.Read())
            {
                string vidMenu = drHasil.GetValue(0).ToString();
                string vnamaMenu = drHasil.GetValue(1).ToString();
                double vhargaMenu = double.Parse(drHasil.GetValue(2).ToString());
                string vDeskripsiMenu = drHasil.GetValue(3).ToString();
                string vStatusMenu = drHasil.GetValue(4).ToString();
                string vIdTenan = drHasil.GetValue(5).ToString(); // Ambil KodeTenan

                MenuMakanan tampung = new MenuMakanan(vidMenu, vnamaMenu, vhargaMenu, vDeskripsiMenu, vStatusMenu, vIdTenan);
                tampung.IdTenan = vIdTenan; // Masukkan ke properti
                listHasil.Add(tampung);
            }
            drHasil.Close();
            return listHasil;
        }
    }
}
