using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class Tenan
    {
        private string idTenan;
        private string namaTenan;
        private double ratingTenan;
        private string lokasiTenan;

        public Tenan()
        {
            this.NamaTenan = "";
            this.RatingTenan = 0;
            this.LokasiTenan = "";
        }
        public Tenan(string namaTenan, double ratingTenan, string lokasiTenan)
        {
            this.NamaTenan = namaTenan;
            this.RatingTenan = ratingTenan;
            this.LokasiTenan = lokasiTenan;
        }

        public string IdTenan { get => idTenan; set => idTenan = value; }
        public string NamaTenan { get => namaTenan; set => namaTenan = value; }
        public double RatingTenan { get => ratingTenan; set => ratingTenan = value; }
        public string LokasiTenan { get => lokasiTenan; set => lokasiTenan = value; }
        

        public static List<Tenan> BacaData(string kolom, string nilai)
        {
            List<Tenan> listHasil = new List<Tenan>();
            string perintah;

            if (kolom == "")
            {
                perintah = "SELECT IdTenan, NamaTenan, RatingTenan, LokasiTenan FROM ttenan";
            }
            else
            {
                perintah = "SELECT IdTenan, NamaTenan, RatingTenan, LokasiTenan FROM ttenan WHERE " + kolom +
                      " LIKE '%" + nilai + "%'";
            }

            MySqlDataReader drHasil = Koneksi.JalankanPerintahSelect(perintah);
            while (drHasil.Read())
            {
                Tenan tenan  = new Tenan();
                tenan.IdTenan = drHasil.GetValue(0).ToString();
                tenan.NamaTenan = drHasil.GetValue(1).ToString();
                tenan.RatingTenan = double.Parse(drHasil.GetValue(2).ToString());
                tenan.LokasiTenan = drHasil.GetValue(3).ToString();
                listHasil.Add(tenan);
            }
            drHasil.Close();
            return listHasil;
        }
    }
}
