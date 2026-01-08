using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class TarifGasRide
    {
        public static decimal HitungTarifPerKM(DateTime waktu)
        {
            TimeSpan jam = waktu.TimeOfDay;

            if ((jam >= new TimeSpan(6, 0, 0) && jam <= new TimeSpan(8, 0, 0)) ||
                (jam >= new TimeSpan(16, 0, 0) && jam <= new TimeSpan(18, 0, 0)))
                return 2000;
            else
                return 1000;
        }
    }
}
