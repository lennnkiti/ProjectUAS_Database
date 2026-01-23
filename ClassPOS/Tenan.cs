using ClassPOS;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

public class Tenan
{
    private string idTenan;
    private string namaTenan;
    private double ratingTenan;
    private Lokasi lokasiTenan; 

    public Tenan()
    {
        IdTenan = "";
        NamaTenan = "";
        RatingTenan = 0;
        LokasiTenan = new Lokasi();
    }

    public Tenan(string idTenan, string namaTenan, double rating, Lokasi lokasi)
    {
        IdTenan = idTenan;
        NamaTenan = namaTenan;
        RatingTenan = rating;
        LokasiTenan = lokasi;
    }

    public string IdTenan { get => idTenan; set => idTenan = value; }
    public string NamaTenan { get => namaTenan; set => namaTenan = value; }
    public double RatingTenan { get => ratingTenan; set => ratingTenan = value; }
    public Lokasi LokasiTenan { get => lokasiTenan; set => lokasiTenan = value; }

    public static List<Tenan> BacaData(string kolom = "", string nilai = "")
    {
        List<Tenan> listHasil = new List<Tenan>();
        string perintah;

        if (kolom == "")
        {
            perintah =
                "SELECT t.KodeTenan, t.NamaTenan, t.RatingTenan, " +
                "l.IdLokasi, l.NamaLokasi, l.Latitude, l.Longitude " +
                "FROM ttenan t INNER JOIN tlokasi l ON t.IdLokasi = l.IdLokasi";
        }
        else
        {
            perintah =
                "SELECT t.KodeTenan, t.NamaTenan, t.RatingTenan, " +
                "l.IdLokasi, l.NamaLokasi, l.Latitude, l.Longitude " +
                "FROM ttenan t INNER JOIN tlokasi l ON t.IdLokasi = l.IdLokasi " +
                $"WHERE {kolom} LIKE '%{nilai}%'";
        }

        MySqlDataReader dr = Koneksi.JalankanPerintahSelect(perintah);

        while (dr.Read())
        {
            Lokasi lokasi = new Lokasi(
                dr.GetValue(3).ToString(),
                dr.GetValue(4).ToString(),
                double.Parse(dr.GetValue(5).ToString()),
                double.Parse(dr.GetValue(6).ToString())
            );

            Tenan tenan = new Tenan(
                dr.GetValue(0).ToString(),
                dr.GetValue(1).ToString(),
                double.Parse(dr.GetValue(2).ToString()),
                lokasi
            );

            listHasil.Add(tenan);
        }

        dr.Close();
        return listHasil;
    }

    public static void UpdateRating(string kodeTenan, int ratingBaru)
    {
        // Hitung rata-rata baru dari tabel history (NotaGasLivery)
        string sqlAvg =
            "SELECT AVG(n.Rating) FROM tnotagaslivery n " +
            "INNER JOIN trequestorder r ON n.IDRequestOrder = r.IDRequestOrder " +
            "INNER JOIN ttenan k ON r.KodeTenan = k.KodeTenan " +
            "WHERE k.KodeTenan = '" + kodeTenan + "'";

        double rata2 = 0;
        MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sqlAvg);
        if (dr.Read() && dr[0] != DBNull.Value)
        {
            double nilaiRata2 = Convert.ToDouble(dr[0]);
            rata2 = Math.Round(nilaiRata2, 2);
        }
        dr.Close();

        // Update tabel Driver
        string sqlUpdate =
            "UPDATE ttenan SET RatingTenan = " + rata2.ToString(System.Globalization.CultureInfo.InvariantCulture) +
            " WHERE KodeTenan = '" + kodeTenan + "'";

        Koneksi.JalankanPerintahDML(sqlUpdate);
    }
}