using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace ClassPOS
{
    public class Koneksi
    {
        private MySqlConnection koneksiDB;

        public Koneksi()
        {
            string conString = "Server=localhost;Database=mydb;Uid=root;Pwd=;";
            koneksiDB = new MySqlConnection();
            koneksiDB.ConnectionString = conString;
            Connect();
        }
        public Koneksi(string server, string namaDatabase, string userID, string password) //Parameter Constructor
        {
            string conString = "Server=" + server + ";Database=" + namaDatabase + ";Uid=" + userID + ";Pwd=" + password + ";";
            koneksiDB = new MySqlConnection();
            koneksiDB.ConnectionString = conString;
            //koneksiDB.ConnectionString = $"Server={server};Database={namaDatabase};Uid={userID};Pwd={password};"; 
            //Bisa pake kayak gini, string constring hapus langsung ke koneksiDB.connectionstring
            Connect();
        }

        public MySqlConnection KoneksiDB { get => koneksiDB; set => koneksiDB = value; }

        public void Connect()
        {
            if (koneksiDB.State == System.Data.ConnectionState.Open)
            {
                koneksiDB.Close();
            }
            else
            {
                koneksiDB.Open();
            }
        }

        public static void JalankanPerintahDML(string perintah)
        {
            Koneksi k = new Koneksi();
            MySqlCommand cmd = new MySqlCommand(perintah, k.KoneksiDB);
            //cmd.ExecuteNonQuery()l karena command yang dieksekusi adalah insert.
            cmd.ExecuteNonQuery();
        }
        public static MySqlDataReader JalankanPerintahSelect(string perintah)
        {
            Koneksi k = new Koneksi();
            MySqlCommand cmd = new MySqlCommand(perintah, k.KoneksiDB);
            //cmd.ExecuteNonQuery()l karena command yang dieksekusi adalah insert.
            MySqlDataReader drHasil = cmd.ExecuteReader();
            return drHasil;
        }
    }
}
