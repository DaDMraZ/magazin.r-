using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace magazin
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            SQLClass.CONN = new MySqlConnection(SQLClass.CONNECTING_SRTING);
            SQLClass.CONN.Open();
           
            Application.Run(new MainForm());
            SQLClass.CONN.Close();
        }
    }
}
