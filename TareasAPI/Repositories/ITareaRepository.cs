using TareasAPI.Models;

namespace TareasAPI.Repositories
{
    public interface ITareaRepository
    {
        List<Tarea> ObtenerTodas();
        Tarea? ObtenerPorId(string id);
        void Crear(Tarea tarea);
        bool Actualizar(string id, Tarea tarea);
        bool Eliminar(string id);
        List<Tarea> ObtenerPorPrioridad(string prioridad);
        List<Tarea> Buscar(string palabra);
        List<Tarea> ObtenerPendientes();
        bool MarcarCompletada(string id);
    }
}
