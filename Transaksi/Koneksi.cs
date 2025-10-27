using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transaksi
{
    internal static class Koneksi
    {
        public static MySqlConnection getConn()
        {
            string str = "Server=localhost;" +
                "Database=db_transaksi;" +
                "User ID= root;" +
                "Password=";
            MySqlConnection conn = new MySqlConnection(str);
            return conn;
        }
    }
}
