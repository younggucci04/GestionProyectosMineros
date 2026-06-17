using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionProyectosMineros
{
    internal class CalculadoraMinera
    {
        public decimal SumarInversiones(List<ProyectoMinero> proyectos)
        {
            return proyectos.Sum(p => p.Inversion);
        }
    }
}
