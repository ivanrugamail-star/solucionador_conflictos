using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SQLite;
using System.Data.Common;
using System.Data.SqlClient;


namespace FlightLib
{
    public class BaseDatosUsuarios
    {
        // Atributo
        private SQLiteConnection cnx = new SQLiteConnection(); //El conector que nos permitirá acceder a la base de datos
        // Codigo para poder iniciar y abrir la base de datos
        public void Iniciar()
        {
            string dataSource = "Data Source = usuarios.db";
            cnx = new SQLiteConnection(dataSource);
            cnx.Open();
        }

        // Para poder cerrarla
        public void Cerrar()
        {
            cnx.Close();
        }

        // Registramos un nuevo usuario en la base de datos
        public int SetUsuario(string usuario, string contraseña)
        {
            string sql = "INSERT INTO usuarios VALUES ('" + usuario + "', '" +  contraseña + "')";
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
        // Buscamos que el usuario y contraseña introducidos sean existentes y coincidentes en la BdD
        public bool SearchUser(string usuario, string contraseña)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM usuarios WHERE usuario = '" +usuario + "' AND  contraseña = '" + contraseña +"'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);
            int count = dt.Rows.Count;
            if (count > 0) { return  true; }
            else { return false; }
        }

        // Buscamos que el usuario existe y se encuentra en la base de datos
        public bool SearchUsername(string usuario)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM usuarios WHERE usuario= '"+ usuario +"'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);
            if (dt.Rows.Count > 0) { return true; }
            else{ return false; }
        }

        //Buscamos que la contraseña introducida esta en la base de datos
        public bool SearchPassword(string contraseña)
        {
            string sql = "SELECT * FROM usuarios WHERE contraseña='" + contraseña + "'";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, cnx))
            {
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
    }
}