using GestorTareas;

var gestor = new GestorTareas.GestorTareas();
gestor.Agregar("Preparar presentación");
gestor.Agregar("Enviar correo al cliente");

gestor.ObtenerPendientes()
      .ToList()
      .ForEach(t => Console.WriteLine($"{t.Id}. {t.Descripcion} - Pendiente"));