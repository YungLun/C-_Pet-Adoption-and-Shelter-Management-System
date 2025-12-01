using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace PetAdoptionSystem
{
    internal class DB
    {
        public static MySqlConnection GetConnection()
        {
            string conStr = "Server=localhost;Port=3306;User id=root;Password=Crazyraccoon;Database=PetDB;";
            MySqlConnection conn = new MySqlConnection(conStr);
            return conn;
        }
    }
}
