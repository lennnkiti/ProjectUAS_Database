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
}