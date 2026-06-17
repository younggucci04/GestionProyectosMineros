using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionProyectosMineros
{
    public class ProyectoMinero
    {
        public string Nombre { get; set; }
        public decimal Inversion { get; set; }
    }

    public class ServicioProyectos
    {
        public decimal CalcularTotalInversion(List<ProyectoMinero> lista)
        {
            return lista.Sum(p => p.Inversion);
        }
    }
}
