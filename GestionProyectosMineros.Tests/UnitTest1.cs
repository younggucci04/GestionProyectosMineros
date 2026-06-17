namespace GestionProyectosMineros.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void TestSumatoriaInversion()
        {
            var servicio = new ServicioProyectos();
            var lista = new List<ProyectoMinero> {
            new ProyectoMinero { Nombre = "Ferrobamba", Inversion = 1753 },
            new ProyectoMinero { Nombre = "Coimolache", Inversion = 598 }
        };

            var resultado = servicio.CalcularTotalInversion(lista);

            Assert.Equal(2351, resultado);
        }
    }
}