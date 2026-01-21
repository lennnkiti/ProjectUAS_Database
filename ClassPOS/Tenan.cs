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
        private double latitudeTenan;
        private double longitudeTenan;

        public Tenan()
        {
            this.IdTenan = "";
            this.NamaTenan = "";
            this.RatingTenan = 0;
            this.LokasiTenan = "";
            this.LatitudeTenan = 0;
            this.LongitudeTenan = 0;
        }
        public Tenan(string idTenan, string namaTenan, double ratingTenan, string lokasiTenan, double latitude, double longitude)
        {
            this.IdTenan = idTenan;
            this.NamaTenan = namaTenan;
            this.RatingTenan = ratingTenan;
            this.LokasiTenan = lokasiTenan;
            this.LatitudeTenan = latitude;
            this.LongitudeTenan = longitude;
        }

        public string IdTenan { get => idTenan; set => idTenan = value; }
        public string NamaTenan { get => namaTenan; set => namaTenan = value; }
        public double RatingTenan { get => ratingTenan; set => ratingTenan = value; }
        public string LokasiTenan { get => lokasiTenan; set => lokasiTenan = value; }
        public double LatitudeTenan { get => latitudeTenan; set => latitudeTenan = value; }
        public double LongitudeTenan { get => longitudeTenan; set => longitudeTenan = value; }

        public static List<Tenan> BacaData(string kolom, string nilai)
        {
            List<Tenan> listHasil = new List<Tenan>();
            string perintah;

            if (kolom == "")
            {
                perintah = "SELECT * FROM ttenan";
            }
            else
            {
                perintah = "SELECT * FROM ttenan WHERE " + kolom +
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
                tenan.LatitudeTenan = double.Parse(drHasil.GetValue(4).ToString());
                tenan.LongitudeTenan = double.Parse(drHasil.GetValue(5).ToString());
                listHasil.Add(tenan);
            }
            drHasil.Close();
            return listHasil;
        }
        public static void TambahData(Tenan objekTambah)
        {
            string perintah = $"INSERT INTO ttenan (KodeTenan, NamaTenan, RatingTenan, LokasiTenan, LatitudeTenan, LongitudeTenan) " +
                              $"VALUES ('{objekTambah.IdTenan}', '{objekTambah.NamaTenan}', '{objekTambah.RatingTenan}', " +
                              $"'{objekTambah.LokasiTenan}', {objekTambah.LatitudeTenan}, {objekTambah.LongitudeTenan})";

            Koneksi.JalankanPerintahDML(perintah);
        }
        public static string GenerateIdTenan()
        {
            string idBaru = "01";
            string perintah = "SELECT MAX(KodeTenan) FROM ttenan";
            MySqlDataReader drHasil = Koneksi.JalankanPerintahSelect(perintah);

            if (drHasil.Read() && drHasil[0] != DBNull.Value)
            {
                string kodeLama = drHasil.GetString(0);
                // Pastikan kodeLama cuma angka sebelum di-parse
                int lastNumber = int.Parse(kodeLama);
                lastNumber++;
                idBaru = lastNumber.ToString("D2");
            }
            drHasil.Close(); 
            return idBaru;
        }
    }
}
