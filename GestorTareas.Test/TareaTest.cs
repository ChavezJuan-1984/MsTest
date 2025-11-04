using Microsoft.VisualStudio.TestTools.UnitTesting;
using GestorTareas;

namespace GestorTareas.Tests
{
    [TestClass]
    public class TareaTests
    {
        [TestMethod]
        public void Completar_DeberiaCambiarEstadoACompletada()
        {
            var tarea = new Tarea(1, "Escribir informe");
            tarea.Completar();
            Assert.IsTrue(tarea.Completada);
        }

        [TestMethod]
        public void CrearTarea_DeberiaGuardarDescripcionCorrecta()
        {
            var tarea = new Tarea(2, "Enviar mail");
            Assert.AreEqual("Enviar mail", tarea.Descripcion);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CrearTarea_SinDescripcion_DeberiaLanzarExcepcion()
        {
            var tarea = new Tarea(3, "");
        }
    }
}
