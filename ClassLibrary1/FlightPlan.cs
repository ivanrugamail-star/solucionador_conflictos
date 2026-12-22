using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class FlightPlan
    {
        // Atributos

        string id; // identificador
        Position initialPosition; // posicion inicial
        Position currentPosition; // posicion actual
        Position finalPosition; // posicion final
        double velocidad, initialVelocidad; // velocidad
        Stack<Position> positions = new Stack<Position>(); // Pila de posiciones (diferentes puntos que recorre el avion)
        string aerolinea; //Nombre de la aerolinea
        int telefono;
        string mail;
        double velocidadpropuesta;
        bool cambioVelocidad=false;//Nos indicara si el avion ha sufrido un cambio de velocidad para resolver conflicto o no.

        // Constructores
        public FlightPlan(string id, string aerolinea, double velocidad, double cpx, double cpy, double fpx, double fpy, string mail, int telefono)
        {
            this.id = id;
            this.aerolinea = aerolinea;
            this.velocidad = velocidad;
            this.initialVelocidad = velocidad;
            this.currentPosition = new Position(cpx, cpy);
            this.finalPosition = new Position(fpx, fpy);
            this.initialPosition = new Position(cpx, cpy);
            this.telefono=telefono;
            this.mail=mail;
            this.velocidadpropuesta = velocidad;
        }

        //Getter y setter del identificador del avion
        public string GetId() 
        { return this.id; }
        public void SetID(string id)
        { this.id = id; }

        //Getter y setter del boolean cambio de velocidad
        public bool GetCambiovelocidad()
        { return this.cambioVelocidad; }
        public void SetCambioVelocidad(bool cambiovelocidad)
        { this.cambioVelocidad= cambiovelocidad; }

        //Getter y setter del e-mail
        public string GetMail()
        { return this.mail; }
        public void SetMail(string mail)
        { this.mail = mail; }

        //Getter y setter del telefono
        public int GetTelefono()
        { return this.telefono; }
        public void SetTelefono(int telefono)
        { this.telefono = telefono; }
        //Getter y setter de la velocidad del avion
        public void SetVelocidad(double velocidad)
        { this.velocidad = velocidad; }

        public void SetVelPropuesta(double velocidad)
        { this.velocidadpropuesta = velocidad; }

        public double GetVelPropuesta()
        { return velocidadpropuesta; }
        public double GetVelocidad()
        {
            if (this.HasArrived())
                return 0;
            else
                return this.velocidad;
        }

        //Getter y setter de la velocidad inicial del vuelo
        public double GetInitialVelocidad()
        { return this.initialVelocidad; }
        public void SetInitialVelocidad(double velocidadinicial)
        { this.initialVelocidad = velocidadinicial ;}

        //Getter y setter de la posicion inicial del vuelo
        public void SetInitialPosition(Position initialPosition)
        { this.initialPosition = initialPosition; }
        public Position GetInitialPosition()
        { return this.initialPosition; }

        //Getter y setter de la posicion en un instante determinado (posicion actual)
        public void SetCurrentPosition(double cpx, double cpy)
        { this.currentPosition = new Position(cpx, cpy); }
        public Position GetCurrentPosition()
        { return this.currentPosition; }

        //Getter y setter de la posicion final del avion
        public void SetFinalPosition(double fpx, double fpy)
        { this.finalPosition = new Position(fpx, fpy);}
        public Position GetFinalPosition()
        { return this.finalPosition;}

        //Getter de las posiciones del vuelo
        public Stack<Position> GetPositionsStack() 
        { return this.positions; }

        //Getter y setter del nombre de la aerolinea
        public void SetAerolinea(string aerolinea)
        { this.aerolinea=aerolinea;}
        public string GetAerolinea() 
        { return this.aerolinea; }

        public double GetAngle()
        {
            double angleRad = 0;
            double Xo, Xf, Yo, Yf, angleDeg;

            Xo = this.GetInitialPosition().GetX();
            Xf = this.GetFinalPosition().GetX();
            Yo = this.GetInitialPosition().GetY();
            Yf = this.GetFinalPosition().GetY();

            // Tenemos en cuenta hacia donde se dirige el avión para calcular el ángulo correcto
            if (Xf - Xo > 0)
                angleRad = Math.Atan((Yf - Yo) / (Xf - Xo));

            else if (Xf - Xo < 0)
                angleRad = Math.PI + Math.Atan((Yf - Yo) / (Xf - Xo));

            else if (Xf - Xo == 0) // Si se mueve verticalmente
            {
                if (Yf - Yo > 0)
                    angleRad = Math.PI / 2; // Avión va dirección sur
                else
                    angleRad = 3 * Math.PI / 2; // Avión va dirección norte
            }
            angleDeg = angleRad * (180.0 / Math.PI);
            return angleDeg;
        }

        public double Distancia(FlightPlan plan)
        // Devuelve la distancia entre nuestro vuelo y otro vuelo
        {
            double distancia = Math.Sqrt(Math.Pow((this.currentPosition.GetX() - plan.GetCurrentPosition().GetX()), 2) + Math.Pow((this.currentPosition.GetY() - plan.GetCurrentPosition().GetY()), 2));
            return distancia;
        }

        public void Mover(double tiempo)
        // Mueve el vuelo a la posicion correspondiente a viajar durante el tiempo que se recibe como parametro
        {
            // Calculamos la distancia recorrida en el tiempo dado
            double distancia = tiempo * this.velocidad / 60;

            // Calculamos las razones trigonométricas
            double hipotenusa = Math.Sqrt((finalPosition.GetX() - currentPosition.GetX()) * (finalPosition.GetX() - currentPosition.GetX()) + (finalPosition.GetY() - currentPosition.GetY()) * (finalPosition.GetY() - currentPosition.GetY()));
            double coseno = (finalPosition.GetX() - currentPosition.GetX()) / hipotenusa;
            double seno = (finalPosition.GetY() - currentPosition.GetY()) / hipotenusa;

            // Calculamos la nueva posición del vuelo
            double x = currentPosition.GetX() + distancia * coseno;
            double y = currentPosition.GetY() + distancia * seno;

            Position nextPosition = new Position(x, y);

            // Modificamos método para que no se pase del destino
            if (this.currentPosition.Distancia(nextPosition) < hipotenusa)
                this.currentPosition = nextPosition;
            else
                this.currentPosition = finalPosition;
            //Cada posicion recorrida se añade a la pila de posiciones
            this.positions.Push(this.currentPosition);
        }

        //Deshace el ultimo movimento realizado en la siumulacion durante el tiempo recibido como parametro
        public void DeshacerMovimiento(double tiempo)
        {
            if (this.positions.Count == 1)
            {
                this.currentPosition = initialPosition;
                this.positions.Clear(); // Reseteamos la pila de posiciones
                this.positions.Push(initialPosition);
            }
            else
            {
                this.positions.Pop();
                this.SetCurrentPosition(this.positions.Peek().GetX(), this.positions.Peek().GetY());
            }
        }

        public bool HasArrived()
        // Notifica si un vuelo ha llegado a su destino
        {
            bool resultado = false;
            if (this.currentPosition == this.finalPosition)
                resultado = true;
            return resultado;
        }

        // Volvemos a la posición inicial y reseteamos la pila de posiciones
        public void Restart()
        {
            this.currentPosition = new Position(this.initialPosition.GetX(), this.initialPosition.GetY());
            this.positions.Clear();
            this.positions.Push(this.initialPosition);
        }

        public bool HayConflicto(FlightPlan p, double distanciaSeguridad)
        {
            bool conflicto = false;

            if (this.currentPosition.Distancia(p.currentPosition) < distanciaSeguridad)
                conflicto = true;

            return conflicto;
        }

        // Fase 10.2: Añadir al formulario un botón que al clicar en él se informará al usuario de si los vuelos
        //entrarán en conflicto o no.
        public bool HabraConflicto(FlightPlan p, double distanciaSeguridad,double V1,double V2)
        {
            double X1, Y1, X2, Y2, cosA, sinA, hipA, cosB, sinB, hipB, D, t;
            double xf1, xo1, yf1, yo1, xf2, xo2, yf2, yo2;

            xo1 = this.GetInitialPosition().GetX();
            yo1 = this.GetInitialPosition().GetY();
            xf1 = this.GetFinalPosition().GetX();
            yf1 = this.GetFinalPosition().GetY();

            xo2 = p.GetInitialPosition().GetX();
            yo2 = p.GetInitialPosition().GetY();
            xf2 = p.GetFinalPosition().GetX();
            yf2 = p.GetFinalPosition().GetY();

            hipA = Math.Sqrt((xf1 - xo1) * (xf1 - xo1) + (yf1 - yo1) * (yf1 - yo1));

            cosA = (xf1 - xo1) / hipA;
            sinA = (yf1 - yo1) / hipA;

            hipB = Math.Sqrt((xf2 - xo2) * (xf2 - xo2) + (yf2 - yo2) * (yf2 - yo2));

            cosB = (xf2 - xo2) / hipB;
            sinB = (yf2 - yo2) / hipB;

            if (V1!=0 && V2!=0)
            {
                t = Math.Abs((cosA * (xo2 * V1 - xo1 * V1) + cosB * (V2 * xo1 - xo2 * V2) + sinA * (yo2 * V1 - yo1 * V1) + sinB * (yo1 * V2 - V2 * yo2))
                / (V1 * V1 + V2 * V2 - 2 * V1 * V2 * (cosA * cosB + sinA * sinB)));
            }
            else
            { t = 0; }
            X1 = xo1 + (t * V1 * cosA);
            Y1 = yo1 + (t * V1 * sinA);

            X2 = xo2 + (t * V2 * cosB);
            Y2 = yo2 + (t * V2 * sinB);

            D = Math.Sqrt((X1 - X2) * (X1 - X2) + (Y1 - Y2) * (Y1 - Y2));

            if (D < distanciaSeguridad || double.IsNaN(D))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        // Resuelve conflicto cambiando la velocidad de un vuelo. Mediante simulacion
        public bool ResolverConflicto(FlightPlan p, double distanciaSeguridad)
        {
            double originalVelA = this.GetVelocidad();
            double originalVelB = p.GetVelocidad();

            while (this.HabraConflicto(p, distanciaSeguridad,this.velocidadpropuesta,p.GetVelPropuesta()))
            {
                this.SetVelPropuesta(this.GetVelPropuesta() - 1);

                if (this.GetVelPropuesta() < 2)
                {
                    // If velocity goes below 2, reset and break
                    this.SetVelPropuesta(originalVelA);
                    break;
                }
            }

            while (p.HabraConflicto(this, distanciaSeguridad,this.velocidad,p.GetVelPropuesta()))
            {
                p.SetVelPropuesta(p.GetVelPropuesta() - 1);

                if (p.GetVelPropuesta() < 2)
                {
                    // If velocity goes below 2, reset and break
                    p.SetVelPropuesta(originalVelB);
                    break;
                }
            }

            // Checkea si el conflicto se ha solucionado
            return !this.HabraConflicto(p, distanciaSeguridad, this.velocidadpropuesta, p.GetVelPropuesta());
        }


        // Intenta resvolver el conflicto entre todos los vuelos de la lista y devuelve si se ha podido resolver el conflicto entre todos los vuelos
        public bool ConflictoResuelto(FlightPlan p, double distanciaSeguridad)
        {
            Stopwatch s = new Stopwatch();
            s.Start();

            while (this.HabraConflicto(p, distanciaSeguridad,this.velocidad,p.GetVelPropuesta()))
            {
                this.ResolverConflicto(p, distanciaSeguridad);

                if (s.Elapsed > TimeSpan.FromMilliseconds(1000))
                    return false;
            }

            s.Stop();
            return true;
        }

        public void EscribeConsola()
        // Escribe en consola los datos del plan de vuelo
        {
            Console.WriteLine("******************************");
            Console.WriteLine("Datos del vuelo: ");
            Console.WriteLine("Identificador: {0}", id);
            // Buscar como escribir datos reales con solo dos decimales (F2 = float con dos decimales)
            Console.WriteLine("Velocidad: {0:F2}", velocidad);
            Console.WriteLine("Posición actual: ({0:F2},{1:F2})", currentPosition.GetX(), currentPosition.GetY());
            if (this.HasArrived())
                Console.WriteLine("Ha llegado al destino");
            Console.WriteLine("******************************");
        }
    }
}
