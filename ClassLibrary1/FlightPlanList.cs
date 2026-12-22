using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class FlightPlanList
    {
        //Atributos

        List<FlightPlan> planList = new List<FlightPlan>();
        List<Stack<Position>> positionsList = new List<Stack<Position>>();

        public void SetFlightPlanList(List<FlightPlan> planList)
        // setter de la lista de planes de vuelo
        {
            this.planList = planList;
        }

        public List<FlightPlan> GetFlightPlanList()
        // getter de los FlightPlanList
        {return this.planList;}

        public void SetPositionsList(List<Stack<Position>> posList)
        { this.positionsList = posList;}

        // Retornamos la losta de posiciones
        public List<Stack<Position>> GetPositionsList()
        {
            return this.positionsList;
        }
        public Stack<Position> GetPositionStack(int i)
        { return this.positionsList[i]; }

        public FlightPlan GetFlightPlan(int i)
        // Obtiene nuestro FlightPlan del FlightPlanList
        {
            if (i < 0 || i >= this.planList.Count)
                return null;
            else
                return this.planList[i];
        }
        public int GetNumPlanList()
        // Devolvemos la cantidad de PlanList
        {
            return this.planList.Count;
        }
        public void ResetearPlanList()
        { this.planList.Clear(); }
        public void AddFlightPlan(FlightPlan p)
        // Añadie nuestro FlightPlan en el FlightPlanList
        {
            this.planList.Add(p);
        }
        //Añade un stack de posiciones a la lista de posiciones
        public void AddPositionStack(Stack<Position>p)
        { this.positionsList.Add(p); }

        public void Mover(double tiempo)
        // Mueve el vuelo a la posición correspondiente a viajar durante el tiempo que se recibe como parametro
        {
            int i = 0;
            while (i < this.planList.Count)
            {
                this.planList[i].Mover(tiempo);
                i++;
            }
        }
        //Deshace el ultimo movimiento de todos los aviones de la lista de flightsplans
        public void DeshacerMovimiento (double tiempo)
        {
            int i = 0;
            while (i < this.planList.Count)
            {
                if (positionsList[i].Count != 0)
                {
                    this.planList[i].DeshacerMovimiento(tiempo);
                }
                i++;
            }
        }
        public bool HasArrived()
        {
            int i = 0;
            while (i < planList.Count)
            {
                if (!this.planList[i].HasArrived())
                    return false;
                i++;
            }
            return true;
        }

        // Devuelve si habra conflicto analizando la lista entera
        public bool HabraConflicto(double distanciaSeguridad)
        {
            bool habraConflicto = false;

            for (int i = 0; (i < planList.Count - 1) && !habraConflicto; i++)
            {
                for (int k = i + 1; (k < this.planList.Count) && !habraConflicto; k++)
                {
                    if (planList[i].GetVelocidad() == planList[i].GetVelPropuesta())
                    {
                        if (planList[i].HabraConflicto(planList[k], distanciaSeguridad, planList[i].GetVelPropuesta(), planList[k].GetVelPropuesta()))
                        { habraConflicto = true; }
                    }
                    else
                    {
                        if (planList[i].HabraConflicto(planList[k], distanciaSeguridad, planList[i].GetVelocidad(), planList[k].GetVelocidad()))
                        { habraConflicto = true; }
                    }
                }
            }
            return habraConflicto;
        }

        // Intenta resvolver el conflicto entre todos los vuelos de la lista y devuelve si se ha podido resolver el conflicto entre todos los vuelos
        public int ResuelveConflicto(double distanciaSeguridad)
        {
            Stopwatch s = new Stopwatch();
            s.Start();
            int j = 0;
            while (HabraConflicto(distanciaSeguridad))
            {
                for (int i = 0; i < (this.planList.Count-1); i++)
                {
                    for (int k = i + 1; k < this.planList.Count; k++)
                    {
                        if (planList[i].HabraConflicto(planList[k], distanciaSeguridad, planList[i].GetVelocidad(), planList[k].GetVelocidad()))
                        {
                            planList[i].ResolverConflicto(planList[k], distanciaSeguridad);
                            if (planList[i].HabraConflicto(planList[k], distanciaSeguridad, planList[i].GetVelPropuesta(), planList[k].GetVelPropuesta()))
                            {
                                j = -1;
                            }
                        }
                    }
                }
                if (s.Elapsed > TimeSpan.FromMilliseconds(2000))
                {
                    j = -1;
                    break;
                }
                else
                { 
                    j = 0; 
                    break;
                }
            }
            s.Stop();
            return j;
        }

        public bool ConflictoResuelto(double distanciaSeguridad)
        // Intenta resvolver el conflicto entre todos los vuelos de la lista y devuelve si se ha podido resolver el conflicto entre todos los vuelos
        {
            bool puedeArreglarse = true;

            int i = 0;
            while (i < this.GetNumPlanList())
            {
                int k = i + 1;
                while (k < this.GetNumPlanList())
                {
                    if (planList[i].GetInitialPosition().Distancia(planList[k].GetInitialPosition()) < distanciaSeguridad ||
                        planList[i].GetFinalPosition().Distancia(planList[k].GetFinalPosition()) < distanciaSeguridad)
                    {
                        puedeArreglarse = false;
                    }
                    k++;
                }
                i++;
            }
            return puedeArreglarse;
        }

        public string AvionesEnConflictoMensaje(double distanciaSeguridad)
        // Devuelve un mensaje con los vuelos que entran en conflicto o te avisa si no hay ningún conflicto
        {
            string res = null;
            for (int i = 0; i < planList.Count-1; i++)
            {
                for (int j = i + 1; j < planList.Count; j++)
                {
                    if (planList[i].HabraConflicto(planList[j], distanciaSeguridad, planList[i].GetVelocidad(), planList[j].GetVelocidad()))
                    {
                        res += Environment.NewLine;
                        res += planList[i].GetId() + " entrará en conflicto con " + planList[j].GetId();
                        res += ";";
                    }
                }
            }
            if (res != null)
            {
                res = res.TrimEnd(Convert.ToChar(" "));
                res = res.TrimEnd(Convert.ToChar(","));
                res += ".";
            }
            else
            {
                res = "No se ha detectado ningún conflicto";
            }
            return res;
        }

        public void Restart()
        // Reinicia todos los vuelos a su posición inicial
        {
            // Sincroniza el tamaño de positionsList con planList
            if (positionsList.Count != planList.Count)
            {
                // Redimensiona positionsList si es necesario
                while (positionsList.Count < planList.Count)
                {
                    // Añade nuevas pilas vacías si faltan elementos
                    positionsList.Add(new Stack<Position>());
                }

                // Si positionsList tiene más elementos que planList, los elimina
                while (positionsList.Count > planList.Count)
                {
                    positionsList.RemoveAt(positionsList.Count - 1);
                }
            }

            // Ahora, reinicia cada vuelo y ajusta sus posiciones
            for (int i = 0; i < planList.Count; i++)
            {
                // Reiniciar el vuelo actual
                planList[i].Restart();
                if (planList[i].GetCambiovelocidad()==true)
                { planList[i].SetVelocidad(planList[i].GetVelPropuesta()); }

                if (planList[i].GetCambiovelocidad() == false)
                { planList[i].SetVelocidad(planList[i].GetInitialVelocidad()); }

                // Limpia la pila de posiciones y añade la posición inicial
                positionsList[i].Clear();
                positionsList[i].Push(planList[i].GetInitialPosition());
            }
        }

        //En la version 2 se requiere que el usuario pueda cargar mas de dos flights plans de un fichero 
        //Consideramos que en el fichero los datos siguen el orden: ID, aerolinea, posicion inicial, posicion final, velocidad
        public List<FlightPlan> LeerFlightPlanList(string nombreFichero)
        {
            try
            {
                List<FlightPlan> planList = new List<FlightPlan>();
                FlightPlan p;

                StreamReader r = new StreamReader(nombreFichero);

                string linea = r.ReadLine();
                int i = 0;
                while (linea != null)
                {
                    string[] trozos = linea.Split('\t');
                    if (trozos.Length == 11)
                    {
                        p = new FlightPlan(trozos[0], trozos[1], Convert.ToDouble(trozos[2]), Convert.ToDouble(trozos[3]), Convert.ToDouble(trozos[4]),
                            Convert.ToDouble(trozos[5]), Convert.ToDouble(trozos[6]), trozos[9], Convert.ToInt32(trozos[10]));
                        p.SetCurrentPosition(Convert.ToDouble(trozos[7]), Convert.ToDouble(trozos[8]));
                        planList.Add(p);
                    }
                    i++;
                    linea = r.ReadLine();
                }
                r.Close();

                return planList;
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"No se encuentra fichero. Error: {ex.Message}");
                return null;
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error de formato: {ex.Message}");
                return null;
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Error en los datos del fichero: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer archivo: {ex.Message}");
                return null;
            }
        }

        // Creamos fichero de flight plan list para que el usuario pueda guardarlos en un fichero para cargarlos a posteriori
        public void EscribirFlightPlanList(List<FlightPlan> planList, string nombreFichero)
        {
            try
            {
                StreamWriter w = new StreamWriter(nombreFichero);
                int i = 0;
                while (i < planList.Count)
                {
                    FlightPlan p = planList[i];
                    w.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6}\t{7}\t{8}\t{9}\t{10}", p.GetId(), p.GetAerolinea(), p.GetVelocidad(),
                        p.GetInitialPosition().GetX(), p.GetInitialPosition().GetY(), p.GetFinalPosition().GetX(), p.GetFinalPosition().GetY()
                        ,p.GetCurrentPosition().GetX(),p.GetCurrentPosition().GetY(),p.GetMail(),p.GetTelefono());
                    i++;
                }
                w.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar: {ex.Message}");
            }
        }

        // Escribimos en un fichero nuevo los puntos de los diferentes flightsplans que queremos guardar para cargarlos a posteriori
        public void EscribirPositionsList(List<Stack<Position>> posList, string nombreFichero)
        {
            try
            {
                StreamWriter w = new StreamWriter(nombreFichero);

                foreach (Stack<Position> positions in posList)
                {
                    if (positions != null)
                    {
                        foreach (Position p in positions)
                        {
                            if (p != null)
                            {
                                w.WriteLine("{0}\t{1}", p.GetX(), p.GetY());
                            }
                            else
                            {
                                Console.WriteLine("Advertencia: Se encontró una posición nula.");
                            }
                        }
                        // Se agrega una línea en blanco entre cada pila
                        w.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine("Advertencia: Se encontró una pila de posiciones nula.");
                    }
                }
                w.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar: {ex.Message}");
            }
        }

        //Lee un fichero que contiene las posiciones de los flight plans
        public List<Stack<Position>> LeerPositionsList(string nombreFichero)
        {
            try
            {
                List<Stack<Position>> posList = new List<Stack<Position>>();
                Stack<Position> currentStack = new Stack<Position>();

                StreamReader r = new StreamReader(nombreFichero);

                string linea = r.ReadLine();
                while (linea != null)
                {
                    if (string.IsNullOrWhiteSpace(linea))
                    {
                        // línea en blanco indica el final de una pila
                        posList.Add(new Stack<Position>(currentStack));
                        currentStack.Clear();
                    }
                    else
                    {
                        string[] trozos = linea.Split('\t');
                        if (trozos.Length == 2)
                        {
                            double x = Convert.ToDouble(trozos[0]);
                            double y = Convert.ToDouble(trozos[1]);
                            Position p = new Position(x, y);
                            currentStack.Push(p);
                        }
                    }
                    linea = r.ReadLine();
                }
                // Agrega la última pila si no termina con una línea en blanco
                if (currentStack.Count > 0)
                    posList.Add(new Stack<Position>(currentStack));

                r.Close();
                return posList;
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"No se encuentra fichero. Error: {ex.Message}");
                return null;
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"Error de formato: {ex.Message}");
                return null;
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Error en los datos del fichero: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer archivo: {ex.Message}");
                return null;
            }
        }
    }
}