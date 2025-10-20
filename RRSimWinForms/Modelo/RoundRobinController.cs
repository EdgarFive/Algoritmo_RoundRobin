using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RRSimWinForms.Modelo
{
    public class RoudRobinController
    {
        private List<RobinModel> procesos;
        private int quantum;

        public RoudRobinController(int quantum = 3)
        {
            this.quantum = quantum;
            procesos = new List<RobinModel>();
        }

        //Agregamos un proceso =====
        public void AgregarProceso(string nombre, int rafaga, int tiempollegada)
        {
            procesos.Add(new RobinModel(nombre, rafaga, tiempollegada));
        }

       
       public List<RobinModel> EjecutarRoundRobin()
        {
            if (quantum <= 0) throw new ArgumentException("El quantum debe ser > 0.");


            // Reiniciar estado y métricas
            foreach (var p in procesos)
            {
                p.RafagaRestante = p.Rafaga;
                p.Inicio = -1;
                p.Fin = 0;
                p.TiempoRetorno = 0; // lo usaremos como FIN absoluto
                p.TiempoEspera = 0;
            }

            int tiempoActual = 0;
            var pendientes = procesos.OrderBy(p => p.TiempoLlegada).ToList();
            var cola = new Queue<RobinModel>();

            // Encola todos los procesos con llegada <= tiempoActual
            void EncolarLlegadosHastaAhora()
            {
                while (pendientes.Any() && pendientes[0].TiempoLlegada <= tiempoActual)
                {
                    cola.Enqueue(pendientes[0]);
                    pendientes.RemoveAt(0);
                }
            }


            while (pendientes.Any() || cola.Any())
            {
                EncolarLlegadosHastaAhora();

                // Si no hay listos, saltar al próximo arribo (no sumar 1 en 1)
                if (!cola.Any())
                {
                    tiempoActual = pendientes[0].TiempoLlegada;
                    EncolarLlegadosHastaAhora();
                }

                var p = cola.Dequeue();

                // Marca la primera vez que se ejecuta (para "Respuesta" si luego la usas)
                if (p.Inicio == -1) p.Inicio = tiempoActual;

                int ejecutar = Math.Min(quantum, p.RafagaRestante);
                p.RafagaRestante -= ejecutar;
                tiempoActual += ejecutar;

                // CLAVE: primero encolar todos los que llegaron durante este quantum
                EncolarLlegadosHastaAhora();

                if (p.RafagaRestante > 0)
                {
                    // Luego re-encolar el proceso que agotó su porción
                    cola.Enqueue(p);
                }
                else
                {
                    // Terminó: fijar FIN y métricas
                    p.Fin = tiempoActual;

                    // En tu entrega "Retorno" = FIN absoluto
                    p.TiempoRetorno = p.Fin;
                    // Espera = Fin - Llegada - Rafaga
                    p.TiempoEspera = p.Fin - p.TiempoLlegada - p.Rafaga;
                }

            }

            return procesos;

        }


        public (double promedioRetorno, double promedioEspera) CalcularPromedios()
        {
            double promedioRetorno = procesos.Average(p => p.TiempoRetorno); // equivale a Average(p => p.Fin)
            double promedioEspera  = procesos.Average(p => p.TiempoEspera);
            return (promedioRetorno, promedioEspera);
        }
    }
}