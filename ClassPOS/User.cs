using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace ClassPOS
{
    public class User
    {
        private string userID;
        private string nama;
        private DateTime tglLahir;
        private string alamat;
        private string username;
        private string password;
        private string email;
        private string gender;
        private int noTelp;
        private string lokasiUser;
        private Status kodeStatus;

        public User(string userID, string nama, DateTime tglLahir, string alamat, string username, string password, 
            string email, string gender, int noTelp, string lokasiUser, Status kodeStatus)
        {
            this.UserID = userID;
            this.Nama = nama;
            this.TglLahir = tglLahir;
            this.Alamat = alamat;
            this.Username = username;
            this.Password = password;
            this.Email = email;
            this.Gender = gender;
            this.NoTelp = noTelp;
            this.LokasiUser = lokasiUser;
            this.KodeStatus = kodeStatus;
        }

        public User()
        {
            this.UserID = "";
            this.Nama = "";
            this.TglLahir = DateTime.Now;
            this.Alamat = "";
            this.Username = "";
            this.Password = "";
            this.Email = "";
            this.Gender = "";
            this.NoTelp = 0;
            this.LokasiUser = "";
            this.KodeStatus = new Status();
        }

        public string UserID { get => userID; set => userID = value; }
        public string Nama { get => nama; set => nama = value; }
        public DateTime TglLahir { get => tglLahir; set => tglLahir = value; }
        public string Alamat { get => alamat; set => alamat = value; }
        public string Username { get => username; set => username = value; }
        public string Password { get => password; set => password = value; }
        public string Email { get => email; set => email = value; }
        public string Gender { get => gender; set => gender = value; }
        public int NoTelp { get => noTelp; set => noTelp = value; }
        public string LokasiUser { get => lokasiUser; set => lokasiUser = value; }
        public Status KodeStatus { get => kodeStatus; set => kodeStatus = value; }

        public static User BacaLogin(string username, string password)
        {
            User userLogin = new User();
            //1. set perintah
            string perintah;

            //perintah buat nampilin data 
            perintah = $"select u.*, s.namastatus from tuser u inner join tstatus s on u.kodestatus = s.kodestatus where username = '{username}' and password ='{password}';";


            //2. execute perintah
            MySqlDataReader dariHasil = Koneksi.JalankanPerintahSelect(perintah);

            //3. baca hasil dari datareader, pindahkan ke list
            if (dariHasil.Read())
            {
                userLogin.UserID = dariHasil.GetValue(0).ToString();
                userLogin.Nama = dariHasil.GetValue(1).ToString();
                userLogin.TglLahir = DateTime.Parse(dariHasil.GetValue(2).ToString());
                userLogin.Alamat = dariHasil.GetValue(3).ToString();
                userLogin.Username = dariHasil.GetValue(4).ToString();
                userLogin.Password = dariHasil.GetValue(5).ToString();
                userLogin.Email = dariHasil.GetValue(6).ToString();
                userLogin.Gender = dariHasil.GetValue(7).ToString();
                userLogin.NoTelp = int.Parse(dariHasil.GetValue(8).ToString());
                userLogin.LokasiUser = dariHasil.GetValue(9).ToString();
                Status vStatus = new Status();
                userLogin.KodeStatus = vStatus;
                vStatus.IdStatus = dariHasil.GetValue(10).ToString();
                vStatus.NamaStatus = dariHasil.GetValue(11).ToString();
                return userLogin;   
            }
            else
            {
                return null;
            }
        }
    }
}
