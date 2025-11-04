namespace GestorTareas
{
    public class GestorTareas
    {
        private readonly List<Tarea> _tareas = new();

        public void Agregar(string descripcion)
        {
            int nuevoId = _tareas.Count + 1;
            var tarea = new Tarea(nuevoId, descripcion);
            _tareas.Add(tarea);
        }

        public IEnumerable<Tarea> ObtenerPendientes()
        {
            return _tareas.Where(t => !t.Completada);
        }

        public IEnumerable<Tarea> ObtenerCompletadas()
        {
            return _tareas.Where(t => t.Completada);
        }
    }
}