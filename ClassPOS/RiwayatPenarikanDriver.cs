using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassPOS
{
    public class RiwayatPenarikanDriver
    {
        private string idPenarikan;
        private DateTime waktu; 
        private double nominal; 
        public string IdPenarikan { get; set; }
        public DateTime Waktu { get; set; } // Nampung TanggalPenarikan
        public double Nominal { get; set; } // Nampung JumlahPenarikan
    }
}
