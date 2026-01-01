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

        public static List<Status> BacaData(string kolom = "", string nilai = "")
        {
            List<Status> listHasil = new List<Status>();
            //1. set perintah
            string perintah;

            //perintah buat nampilin data
            if (kolom == "") //Jika kosong, artinya ambil semua data dari tabel
            {
                perintah = "SELECT * FROM mydb.tStatus;"; //dalam "" itu dari MySQL work bench, copas dari tabel kategori pas di run, biar tau kalo dia error ga pake MySQL
            }
            else // jika kolom tidak kosong, sesuaikan filternya
            {
                perintah = $"SELECT * FROM mydb.tStatus where {kolom} like '%{nilai}%'";
            }


            //2. execute perintah
            MySqlDataReader dariHasil = Koneksi.JalankanPerintahSelect(perintah);

            //3. baca hasil dari datareader, pindahkan ke list
            while (dariHasil.Read())
            {
                string vIdJabatan = dariHasil.GetValue(0).ToString();

                string vNamaJabatan = dariHasil.GetValue(1).ToString();

                Status tampung = new Status(vIdJabatan, vNamaJabatan);
                //tampung.IdJabatan = dariHasil.GetValue(0).ToString();
                //tampung.NamaJabatan = dariHasil.GetValue(1).ToString();
                listHasil.Add(tampung);
            }

            //4. kembalikan hasil
            return listHasil;
        }
        public override string ToString()
        {
            return NamaStatus;
        }
    }
}
