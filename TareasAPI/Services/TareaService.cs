using TareasAPI.Models;
using TareasAPI.Repositories;

namespace TareasAPI.Services
{
    public class TareaService : ITareaService
    {
        private readonly ITareaRepository _repository;

        public TareaService(ITareaRepository repository)
        {
            _repository = repository;
        }

        public List<Tarea> ObtenerTodas()
        {
            return _repository.ObtenerTodas();
        }

        public Tarea? ObtenerPorId(string id)
        {
            return _repository.ObtenerPorId(id);
        }

        public Tarea Crear(Tarea tarea)
        {
            _repository.Crear(tarea);
            return tarea;
        }

        public Tarea? Actualizar(string id, Tarea tarea)
        {
            var actualizado = _repository.Actualizar(id, tarea);
            return actualizado ? tarea : null;
        }

        public bool Eliminar(string id)
        {
            return _repository.Eliminar(id);
        }

        public List<Tarea> ObtenerPorPrioridad(string prioridad)
        {
            return _repository.ObtenerPorPrioridad(prioridad);
        }

        public List<Tarea> Buscar(string palabra)
        {
            return _repository.Buscar(palabra);
        }

        public List<Tarea> ObtenerPendientes()
        {
            return _repository.ObtenerPendientes();
        }

        public bool MarcarCompletada(string id)
        {
            return _repository.MarcarCompletada(id);
        }
    }
}
