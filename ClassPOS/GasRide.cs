using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class GasRide
    {
        public static double HitungJarak(Lokasi a, Lokasi b)
        {
            double R = 6371;
            double dLat = (b.Latitude - a.Latitude) * Math.PI / 180;
            double dLon = (b.Longitude - a.Longitude) * Math.PI / 180;

            double lat1 = a.Latitude * Math.PI / 180;
            double lat2 = b.Latitude * Math.PI / 180;

            double h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(lat1) * Math.Cos(lat2) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            double c = 2 * Math.Asin(Math.Sqrt(h));
            return R * c;
        }

        public static double HitungHargaJarak(double jarak, DateTime waktu)
        {
            int jam = waktu.Hour;

            if ((jam >= 6 && jam <= 8) || (jam >= 16 && jam <= 18))
                return jarak * 2000;
            else
                return jarak * 1000;
        }
    }
}
