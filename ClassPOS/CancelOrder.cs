using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class CancelOrder
    {
        private string idCancelOrder;
        private RequestOrder requestOrder;
        private string alasanCancel;
        private DateTime waktuCancel;
        public CancelOrder()
        {
            this.IdCancelOrder = "";
            this.RequestOrder = new RequestOrder();
            this.AlasanCancel = "";
            this.WaktuCancel = DateTime.Now;
        }
        public CancelOrder(string idCancelOrder, RequestOrder requestOrder, string alasanCancel, DateTime waktuCancel)
        {
            this.IdCancelOrder = idCancelOrder;
            this.RequestOrder = requestOrder;
            this.AlasanCancel = alasanCancel;
            this.WaktuCancel = waktuCancel;
        }
        public string IdCancelOrder { get => idCancelOrder; set => idCancelOrder = value; }
        public RequestOrder RequestOrder { get => requestOrder; set => requestOrder = value; }
        public string AlasanCancel { get => alasanCancel; set => alasanCancel = value; }
        public DateTime WaktuCancel { get => waktuCancel; set => waktuCancel = value; }

        public static void TambahData(CancelOrder c)
        {
            string perintah =
                "INSERT INTO tcancelorder(IdCancelOrder, IDRequestOrder, AlasanCancel, WaktuCancel) VALUES (" +
                "'" + c.IdCancelOrder + "', " +
                "'" + c.RequestOrder.IdRequestOrder + "', " +
                "'" + c.AlasanCancel + "', " +
                "'" + c.WaktuCancel.ToString("yyyy-MM-dd HH:mm:ss") + "')";

            Koneksi.JalankanPerintahDML(perintah);
        }

        public static void BatalkanPesanan(RequestOrder r)
        {
            string perintah =
                "UPDATE trequestorder SET " +
                "StatusRequest = 'Cancel' " +
                "WHERE IDRequestOrder = '" + r.IdRequestOrder + "'";
            Koneksi.JalankanPerintahDML(perintah);
        }
        public static string GenerateIdCancelOrder()
        {
            string idBaru = "01";

            string perintah = "SELECT MAX(IdCancelOrder) FROM tcancelorder";
            MySqlDataReader drHasil = Koneksi.JalankanPerintahSelect(perintah);

            if (drHasil.Read() && drHasil[0] != DBNull.Value)
            {
                int lastNumber = int.Parse(drHasil.GetString(0));
                lastNumber++;
                idBaru = lastNumber.ToString("D2"); // 0001, 0002, dst
            }

            return idBaru;
        }

        public static List<CancelOrder> BacaCancel(DateTime tglAwal, DateTime tglAkhir)
        {
            List<CancelOrder> listCancel = new List<CancelOrder>();

            string sql =
                "SELECT IdCancelOrder, IDRequestOrder, AlasanCancel, WaktuCancel " +
                "FROM tcancelorder " +
                "WHERE WaktuCancel BETWEEN '" +
                tglAwal.ToString("yyyy-MM-dd HH:mm:ss") + "' AND '" +
                tglAkhir.ToString("yyyy-MM-dd HH:mm:ss") + "'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(sql);

            while (dr.Read())
            {
                CancelOrder c = new CancelOrder();
                c.IdCancelOrder = dr.GetValue(0).ToString();

                RequestOrder r = new RequestOrder();
                r.IdRequestOrder = dr.GetValue(1).ToString();
                c.RequestOrder = r;

                c.AlasanCancel = dr.GetValue(2).ToString();
                c.WaktuCancel = DateTime.Parse(dr.GetValue(3).ToString());

                listCancel.Add(c);
            }

            dr.Close();
            return listCancel;
        }

    }
}
