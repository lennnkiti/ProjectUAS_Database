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

        public MenuMakanan()
        {
            this.IdMenu = "";
            this.NamaMenu = "";
            this.HargaMenu = 0;
        }
        public MenuMakanan(string idMenu, string namaMenu, double hargaMenu, string deskripsiMenu, string statusMenu)
        {
            this.IdMenu = idMenu;
            this.NamaMenu = namaMenu;
            this.HargaMenu = hargaMenu;
            this.DeskripsiMenu = deskripsiMenu;
            this.StatusMenu = statusMenu;
        }
        public string IdMenu { get; set; }
        public string NamaMenu { get => namaMenu; set => namaMenu = value; }
        public double HargaMenu { get => hargaMenu; set => hargaMenu = value; }
        public Tenan Tenan { get => tenan; set => tenan = value; }
        public string DeskripsiMenu { get => deskripsiMenu; set => deskripsiMenu = value; }
        public string StatusMenu { get => statusMenu; set => statusMenu = value; }

        public static List<MenuMakanan> BacaData(string idTenan)
        {
            List<MenuMakanan> listHasil = new List<MenuMakanan>();
            string perintah = "select kodemenu, namamenu, hargamenu, deskripsimenu, statusmenu from tmenu where KodeTenan = '" + idTenan + "'";
            
            MySqlDataReader drHasil = Koneksi.JalankanPerintahSelect(perintah);
            while (drHasil.Read())
            {
                string vidMenu = drHasil.GetValue(0).ToString();
                string vnamaMenu = drHasil.GetValue(1).ToString();
                double vhargaMenu = double.Parse(drHasil.GetValue(2).ToString());
                string vDeskripsiMenu = drHasil.GetValue(3).ToString();
                string vStatusMenu = drHasil.GetValue(4).ToString();
                MenuMakanan tampung = new MenuMakanan(vidMenu, vnamaMenu, vhargaMenu, vDeskripsiMenu, vStatusMenu );
                listHasil.Add(tampung);
            }
            return listHasil;
        }
    }
}
