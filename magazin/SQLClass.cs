using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace magazin
{
    public static class SQLClass
    {
        public const string CONNECTING_SRTING =
        "SslMode=none;server=localhost;database=magazine;port=3306;Uid=root";

        public static MySqlConnection CONN;

        //Функция Select-запроса
        public static List<string> mySelect(string cmdText)
        {
            List<string> list = new List<string>();
            MySqlCommand cmd = new MySqlCommand(cmdText, CONN);
            DbDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                for (int i = 0; i < dr.FieldCount; i++)
                {
                    list.Add(dr.GetValue(i).ToString());
                }
            }
            dr.Close();
            return list;
        }

        //Функция INSERT-запроса
        public static void myUpdate(string cmdText)
        {
            MySqlCommand cmd = new MySqlCommand(cmdText, CONN);
            DbDataReader dr = cmd.ExecuteReader();
            dr.Close();
        }

    }
}

