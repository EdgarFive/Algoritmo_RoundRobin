using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RRSimWinForms.Modelo
{
    public class RobinModel
    {
        public string Nombre { get; set; }
        public int Rafaga { get; set; }
        public int TiempoLlegada { get; set; }


        public int Inicio { get; set; } = -1;        // primer instante en que corre (para "Respuesta")
        public int Fin { get; set; }                 // tiempo ABSOLUTO cuando termina
        public int RafagaRestante { get; set; }


        public int TiempoRetorno { get; set; }
        public int TiempoEspera { get; set; }


        public int Turnaround => Fin - TiempoLlegada;            // Fin - Llegada
        public int Espera => Turnaround - Rafaga;                // igual que TiempoEspera
        public int Respuesta => (Inicio < 0) ? 0 : (Inicio - TiempoLlegada);


        public RobinModel()
        {
            
        }
       
        // Agregar constructor
        public RobinModel(string nombre, int rafaga, int tiempoLlegada)
        {
            Nombre = nombre;
            Rafaga = rafaga;
            TiempoLlegada = tiempoLlegada;

            RafagaRestante = rafaga;
            Fin = 0;
            Inicio = -1;

            TiempoRetorno = 0;
            TiempoEspera = 0;
        }
        
        // Constructor sin parámetros para cuando sea necesario
        
    

    }
}
