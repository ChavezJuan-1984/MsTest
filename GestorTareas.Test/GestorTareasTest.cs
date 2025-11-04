using Microsoft.VisualStudio.TestTools.UnitTesting;
using GestorTareas;
using System.Linq;

namespace GestorTareas.Tests
{
    [TestClass]
    public class GestorTareasTests
    {
        [TestMethod]
        public void Agregar_DeberiaIncrementarCantidadDeTareas()
        {
            var gestor = new GestorTareas();
            gestor.Agregar("Tarea A");
            gestor.Agregar("Tarea B");

            var pendientes = gestor.ObtenerPendientes();

            Assert.AreEqual(2, pendientes.Count());
        }
    }
}
