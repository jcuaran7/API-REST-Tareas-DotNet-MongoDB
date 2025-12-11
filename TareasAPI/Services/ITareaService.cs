using TareasAPI.Models;

namespace TareasAPI.Services
{
    public interface ITareaService
    {
        List<Tarea> ObtenerTodas();
        Tarea? ObtenerPorId(string id);
        Tarea Crear(Tarea tarea);
        Tarea? Actualizar(string id, Tarea tarea);
        bool Eliminar(string id);
        List<Tarea> ObtenerPorPrioridad(string prioridad);
        List<Tarea> Buscar(string palabra);
        List<Tarea> ObtenerPendientes();
        bool MarcarCompletada(string id);
    }
}
