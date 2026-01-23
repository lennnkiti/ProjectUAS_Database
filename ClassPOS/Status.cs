using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class Status
    {
        private string idStatus;
        private string namaStatus;

        public Status()
        {
            this.IdStatus = "";
            this.NamaStatus = "";
        }
        public Status(string idStatus, string namaStatus)
        {
            this.IdStatus = idStatus;
            this.NamaStatus = namaStatus;
        }

        public string IdStatus { get => idStatus; set => idStatus = value; }
        public string NamaStatus { get => namaStatus; set => namaStatus = value; }
    }
}
