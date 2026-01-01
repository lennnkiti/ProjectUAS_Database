using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class Lokasi
    {
        private string idLokasi;
        private string namaLokasi;
        private double latitude;
        private double longitude;

        public Lokasi()
        {
            this.IdLokasi = "";
            this.NamaLokasi = "";
            this.Latitude = 0;
            this.Longitude = 0;
        }
        public Lokasi(string idLokasi, string namaLokasi, double latitude, double longitude)
        {
            this.IdLokasi = idLokasi;
            this.NamaLokasi = namaLokasi;
            this.Latitude = latitude;
            this.Longitude = longitude;
        }
        public string IdLokasi { get => IdLokasi; set => IdLokasi = value; }
        public string NamaLokasi { get => NamaLokasi; set => NamaLokasi = value; }
        public double Latitude { get => latitude; set => latitude = value; }
        public double Longitude { get => longitude; set => longitude = value; }

    }
}
