using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class Position
    {
        // Atributos

        double x; // coordenada Y 
        double y; // coordenada x 

        // Constructores
        public Position(double x, double y)
        {
            this.x = x;
            this.y = y;
        }

        // Metodos

        public double GetX()
        // getter del atributo x
        {
            return x;
        }

        public double GetY()
        // getter del atributo y
        {
            return y;
        }

        public double Distancia(Position b)
        // retorna la distancia entre las dos Position
        {
            double resultado = Math.Sqrt((this.x - b.x) * (this.x - b.x) + (this.y - b.y) * (this.y - b.y));
            return resultado;
        }
    }
}
