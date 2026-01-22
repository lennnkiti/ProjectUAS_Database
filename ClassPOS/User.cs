using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;


namespace ClassPOS
{
    public class User
    {
        private string userID;
        private string nama;
        private DateTime tglLahir;
        private string alamat;
        private string email;
        private string gender;
        private string noTelp;
        private string username;
        private string password;
        private double poin;
        private double saldo;
        private Status kodeStatus;

        public User(string userID, string nama, DateTime tglLahir, string alamat, 
            string email, string gender, string noTelp, string username, string password, Status kodeStatus)
        {
            this.UserID = userID;
            this.Nama = nama;
            this.TglLahir = tglLahir;
            this.Alamat = alamat;
            this.Email = email;
            this.Gender = gender;
            this.NoTelp = noTelp;
            this.Username = username;
            this.Password = password;
            this.KodeStatus = kodeStatus;

        }

        public User()
        {
            this.UserID = "";
            this.Nama = "";
            this.TglLahir = DateTime.Now;
            this.Alamat = "";
            this.Email = "";
            this.Gender = "";
            this.NoTelp = "";
            this.Username = "";
            this.Password = "";
            this.KodeStatus = new Status();
        }

        public User(string userID, string nama, DateTime tglLahir, string alamat, string email, string gender, string noTelp, string username, string password, int poin, double saldo, Status kodeStatus)
        {
            this.UserID = userID;
            this.Nama = nama;
            this.TglLahir = tglLahir;
            this.Alamat = alamat;
            this.Email = email;
            this.Gender = gender;
            this.NoTelp = noTelp;
            this.Username = username;
            this.Password = password;
            this.Poin = poin;
            this.Saldo = saldo;
            this.KodeStatus = kodeStatus;
        }

        public string UserID { get => userID; set => userID = value; }
        public string Nama { get => nama; set => nama = value; }
        public DateTime TglLahir { get => tglLahir; set => tglLahir = value; }
        public string Alamat { get => alamat; set => alamat = value; }
        public string Email { get => email; set => email = value; }
        public string Gender { get => gender; set => gender = value; }
        public string NoTelp { get => noTelp; set => noTelp = value; }
        public string Username { get => username; set => username = value; }
        public string Password { get => password; set => password = value; }
        public Status KodeStatus { get => kodeStatus; set => kodeStatus = value; }
        public double Poin { get => poin; set => poin = value; }
        public double Saldo { get => saldo; set => saldo = value; }

        public static User BacaLogin(string username, string password)
        {
            User userLogin = new User();
            //1. set perintah
            string perintah;

            //perintah buat nampilin data 
            perintah = $"select u.*, s.namastatus from tuser u inner join tstatus s on u.kodestatus = s.kodestatus where u.username = '{username}' and u.password ='{password}';";


            //2. execute perintah
            MySqlDataReader dariHasil = Koneksi.JalankanPerintahSelect(perintah);

            //3. baca hasil dari datareader, pindahkan ke list
            if (dariHasil.Read())
            {
                userLogin.UserID = dariHasil.GetValue(0).ToString();
                userLogin.Nama = dariHasil.GetValue(1).ToString();
                userLogin.TglLahir = DateTime.Parse(dariHasil.GetValue(2).ToString());
                userLogin.Alamat = dariHasil.GetValue(3).ToString();
                userLogin.Email = dariHasil.GetValue(4).ToString();
                userLogin.Gender = dariHasil.GetValue(5).ToString();
                userLogin.NoTelp = dariHasil.GetValue(6).ToString();
                userLogin.Username = dariHasil.GetValue(7).ToString();
                userLogin.Password = dariHasil.GetValue(8).ToString();
                userLogin.Poin = int.Parse(dariHasil.GetValue(9).ToString());
                userLogin.Saldo = double.Parse(dariHasil.GetValue(10).ToString());
                Status vStatus = new Status();
                userLogin.KodeStatus = vStatus;
                vStatus.IdStatus = dariHasil.GetValue(11).ToString();
                vStatus.NamaStatus = dariHasil.GetValue(12).ToString();
                
                return userLogin;   
            }
            else
            {
                return null;
            }
        }
        public static void TambahData(User objekTambah)
        {
            // 1. cek email
            string cekEmail = $"SELECT COUNT(*) FROM tuser WHERE email = '{objekTambah.Email}'";
            MySqlDataReader drEmail = Koneksi.JalankanPerintahSelect(cekEmail);
            drEmail.Read();
            if (Convert.ToInt32(drEmail[0]) > 0)
                throw new Exception("Email sudah terdaftar.");

            // 2. cek no telp
            string cekTelp = $"SELECT COUNT(*) FROM tuser WHERE nomortelp = '{objekTambah.NoTelp}'";
            MySqlDataReader drTelp = Koneksi.JalankanPerintahSelect(cekTelp);
            drTelp.Read();
            if (Convert.ToInt32(drTelp[0]) > 0)
                throw new Exception("Nomor HP sudah terdaftar.");

            // 3. insert data
            string perintah = $"INSERT INTO `mydb`.`tuser` (`IdUser`, `Nama`, `TglLahir`, `Alamat`, `Email`, `Gender`, `NomorTelp`, `Username`, `Password`, `Poin`, `Saldo`, `KodeStatus`) VALUES('{objekTambah.UserID}', '{objekTambah.Nama}', '{objekTambah.TglLahir.ToString("yyyy-MM-dd")}', '{objekTambah.Alamat}', '{objekTambah.Email}', '{objekTambah.Gender}', '{objekTambah.NoTelp}', '{objekTambah.Username}', '{objekTambah.Password}', '{0}', '{0}', '{objekTambah.KodeStatus.IdStatus}');";
            Koneksi.JalankanPerintahDML(perintah);
        }

        public static string GenerateIdUser()
        {
            string idBaru = "01";

            string perintah = "SELECT MAX(IdUser) FROM tuser";
            MySqlDataReader drHasil = Koneksi.JalankanPerintahSelect(perintah);

            if (drHasil.Read() && drHasil[0] != DBNull.Value)
            {
                int lastNumber = int.Parse(drHasil.GetString(0));
                lastNumber++;
                idBaru = lastNumber.ToString("D2"); // 0001, 0002, dst
            }

            return idBaru;  
        }
        public bool SaldoCukup(double total)
        {
            return Saldo >= total;
        }
        public void KurangiSaldo(double total)
        {
            string sql =
                "UPDATE tuser SET Saldo = Saldo - " + total +
                " WHERE IdUser = '" + UserID + "'";

            Koneksi.JalankanPerintahDML(sql);
            Saldo -= total;
        }

        public void UpdateSaldoUser(double total, string userIDInput)
        {
            string sql =
                "UPDATE tuser SET Saldo = Saldo + " + total +
                " WHERE IdUser = '" + userIDInput + "'";
            Koneksi.JalankanPerintahDML(sql);
        }

        public bool PoinCukup(double total)
        {
            if (total % 5000 != 0)
                return false;

            return Poin >= total;
        }
        public void KurangiPoin(double total)
        {
            string sql =
                "UPDATE tuser SET Poin = Poin - " + total +
                " WHERE IdUser = '" + UserID + "'";

            Koneksi.JalankanPerintahDML(sql);
            Poin -= total;
        }
        public static void TambahPoinTransaksi(User user, double totalHarga)
        {
            // Hitung poin: (Total / 1000) * 10
            int poinBaru = ((int)totalHarga / 1000) * 10;

            string sql = "UPDATE tuser SET Poin = Poin + " + poinBaru +
                         " WHERE IdUser = '" + user.UserID + "'"; //

            Koneksi.JalankanPerintahDML(sql);
            user.Poin += poinBaru;
        }
        public override string ToString()
        {
            return Nama;
        }

    }
}
