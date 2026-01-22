using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassPOS
{
    public class AdminReport
    {
        // Properties mapping to various report columns
        public string Nama { get; set; } // Driver Name, Motor Brand, etc.
        public string Keterangan { get; set; } // Reason, Status, etc.
        public DateTime Tanggal { get; set; } // Date
        public double Jumlah { get; set; } // Total Sales, Count, etc.
        public string Kelompok { get; set; } // Age Group, etc.

        public AdminReport() { }
    }
}
