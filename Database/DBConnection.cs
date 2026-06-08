using MySql.Data;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_GUI.FileHandler
{
    internal class DBConnection
    {
        public static MySqlConnection Connect()
        {
            string myConnectionString = "server=localhost;user=root;password=mo1234;database=oop-application;";
            MySqlConnection myConnection = new MySqlConnection(myConnectionString);
            return myConnection;
        }
    }
}
