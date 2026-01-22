using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class ReportOrder
    {
        private string idReportOrder;
        private RequestOrder requestOrder;
        private string alasanReport;
        private DateTime waktuReport;
        public ReportOrder()
        {
            this.IdReportOrder = "";
            this.RequestOrder = new RequestOrder();
            this.AlasanReport = "";
            this.WaktuReport = DateTime.Now;
        }
        public ReportOrder(string idReportOrder, RequestOrder requestOrder, string isiReport, DateTime waktuReport)
        {
            this.IdReportOrder = idReportOrder;
            this.RequestOrder = requestOrder;
            this.AlasanReport = isiReport;
            this.WaktuReport = waktuReport;
        }
        public string IdReportOrder { get => idReportOrder; set => idReportOrder = value; }
        public RequestOrder RequestOrder { get => requestOrder; set => requestOrder = value; }
        public string AlasanReport { get => alasanReport; set => alasanReport = value; }
        public DateTime WaktuReport { get => waktuReport; set => waktuReport = value; }

        public static void TambahData(ReportOrder r)
        {
            string perintah = $"INSERT INTO treportorder(IdReportOrder, IDRequestOrder, AlasanReport, WaktuReport) VALUES (" +
                "'" + r.IdReportOrder + "', " +
                "'" + r.RequestOrder.IdRequestOrder + "', " +
                "'" + r.AlasanReport + "', " +
                "'" + r.WaktuReport.ToString("yyyy-MM-dd HH:mm:ss") + "')";

            Koneksi.JalankanPerintahDML(perintah);
        }
        public static string GenerateIdReportOrder()
        {
            string idBaru = "01";

            string perintah = "SELECT MAX(IdReportOrder) FROM treportorder";
            MySqlDataReader drHasil = Koneksi.JalankanPerintahSelect(perintah);

            if (drHasil.Read() && drHasil[0] != DBNull.Value)
            {
                int lastNumber = int.Parse(drHasil.GetString(0));
                lastNumber++;
                idBaru = lastNumber.ToString("D2"); // 0001, 0002, dst
            }

            return idBaru;
        }

        public static List<ReportOrder> BacaReportOrder(DateTime tglAwal, DateTime tglAkhir)
        {
            List<ReportOrder> listReportOrder = new List<ReportOrder>();

            string perintah =
                "SELECT * FROM treportorder " +
                "WHERE WaktuReport BETWEEN '" +
                tglAwal.ToString("yyyy-MM-dd HH:mm:ss") + "' AND '" +
                tglAkhir.ToString("yyyy-MM-dd HH:mm:ss") + "'";

            MySqlDataReader dr = Koneksi.JalankanPerintahSelect(perintah);

            while (dr.Read())
            {
                ReportOrder reportOrder = new ReportOrder();
                reportOrder.IdReportOrder = dr.GetValue(0).ToString();

                RequestOrder req = new RequestOrder();
                req.IdRequestOrder = dr.GetValue(1).ToString();
                reportOrder.RequestOrder = req;

                reportOrder.AlasanReport = dr.GetValue(2).ToString();
                reportOrder.WaktuReport = DateTime.Parse(dr.GetValue(3).ToString());

                listReportOrder.Add(reportOrder);
            }

            dr.Close();
            return listReportOrder;
        }

    }
}
