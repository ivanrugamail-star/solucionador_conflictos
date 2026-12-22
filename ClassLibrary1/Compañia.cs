using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class Compañia
    {
        CompañiasDB db = new CompañiasDB();
        string name;
        int tlf;
        string email;

        public Compañia(string name, int tlf, string email)
        {
            this.name = name;
            this.tlf = tlf;
            this.email = email;
            db.Iniciar();
            if (db.SearchCompany(name, tlf, email) == false)
            {
                db.SetCompany(name, tlf, email);
            }
            db.Cerrar();

        }

        public string GetName()
        {
            return this.name;
        }

        public string GetEmail()
        {
            return this.email;
        }

        public int GetTlf()
        {
            return this.tlf;
        }
    }
}
