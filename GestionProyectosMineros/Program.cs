using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionProyectosMineros
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var calculadora = new CalculadoraMinera();

            // 2. Creamos la lista de proyectos (Datos del caso 2024)
            var listaProyectos = new List<ProyectoMinero>
            {
                new ProyectoMinero { Nombre = "Reposición Ferrobamba", Inversion = 1753 },
                new ProyectoMinero { Nombre = "Coimolache Sulfuros", Inversion = 598 }
            };

            // 3. Ejecutamos la lógica de cálculo
            decimal total = calculadora.SumarInversiones(listaProyectos);

            // 4. Mostramos el resultado
            Console.WriteLine("----- Reporte de la Inversión Minera -----");
            Console.WriteLine($"Total invertido en los proyectos seleccionados: US$ {total} millones");

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
