using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class CompañiasDB
    {
        private const string DatabaseFileName = "usuarios.db";
        private SQLiteConnection cnx = new SQLiteConnection();

        public void Iniciar()
        {
            string dataSource = "Data Source = usuarios.db";
            cnx = new SQLiteConnection(dataSource);
            cnx.Open();
        }

        public void Cerrar()
        {
            cnx.Close();
        }

        public int SetCompany(string name, int tlf, string email)
        {
            string sql = "INSERT INTO companies VALUES ('" + name + "', '" + tlf + "', '" + email + "')";
            SQLiteCommand cmd = new SQLiteCommand(sql, cnx);
            int filasAfectadas = cmd.ExecuteNonQuery();
            if (filasAfectadas == 1)
            {
                return 0;
            }
            else
            {
                return -1;
            }
        }

        public bool SearchCompany(string name, int tlf, string email)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companies WHERE name= '" + name + "' AND telephone = " + tlf + " AND email = '" + email + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            int i = adp.Fill(dt);
            if (i == 0)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public int SearchCompanyName(string name)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companies WHERE name = '" + name + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            int rows = adp.Fill(dt);
            if (rows == 0)
            {
                return 0;
            }
            else { return 1;}
        }
        public DataTable SeeAllData()
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companies";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            int rows = adp.Fill(dt);
            return dt;
        }

        public int DeleteCompany(string name, int tlf, string email)
        {
            string query = "DELETE FROM companies WHERE name= '" + name + "' AND telephone = " + tlf + " AND email = '" + email + "'";
            SQLiteCommand cmd = new SQLiteCommand(query, cnx);
            int filasAfectadas = cmd.ExecuteNonQuery();
            if (filasAfectadas == 1)
            {
                return 0;
            }
            else
            {
                return -1;
            }
        }

        public int UpdateCompany(string name, int tlf, string email, string newname, int newtlf, string newemail)
        {
            string query = "UPDATE companies SET name = '" + newname + "' , telephone = " + tlf + " , email = '" + newemail + "' WHERE name = '" + name + "' AND telephone = " + newtlf + " AND email = '" + email + "'";
            SQLiteCommand cmd = new SQLiteCommand(query, cnx);
            int filasAfectadas = cmd.ExecuteNonQuery();
            if (filasAfectadas == 1)
            {
                return 0;
            }
            else
            {
                return -1;
            }
        }
    }
}
