using MongoDB.Driver;
using TareasAPI.Models;

namespace TareasAPI.Repositories
{
    public class TareaRepository : ITareaRepository
    {
        private readonly IMongoCollection<Tarea> _tareas;

        public TareaRepository(IMongoDatabase database)
        {
            _tareas = database.GetCollection<Tarea>("Result");
        }

        public List<Tarea> ObtenerTodas()
        {
            return _tareas.Find(_ => true).ToList();
        }

        public Tarea? ObtenerPorId(string id)
        {
            return _tareas.Find(t => t.Id == id).FirstOrDefault();
        }

        public void Crear(Tarea tarea)
        {
            _tareas.InsertOne(tarea);
        }

        public bool Actualizar(string id, Tarea tarea)
        {
            tarea.Id = id;
            var resultado = _tareas.ReplaceOne(t => t.Id == id, tarea);
            return resultado.ModifiedCount > 0;
        }

        public bool Eliminar(string id)
        {
            var resultado = _tareas.DeleteOne(t => t.Id == id);
            return resultado.DeletedCount > 0;
        }

        public List<Tarea> ObtenerPorPrioridad(string prioridad)
        {
            return _tareas.Find(t => t.Prioridad.ToLower() == prioridad.ToLower()).ToList();
        }

        public List<Tarea> Buscar(string palabra)
        {
            return _tareas.Find(t => t.Descripcion.ToLower().Contains(palabra.ToLower())).ToList();
        }

        public List<Tarea> ObtenerPendientes()
        {
            return _tareas.Find(t => t.Completada == false).ToList();
        }

        public bool MarcarCompletada(string id)
        {
            var filtro = Builders<Tarea>.Filter.Eq(t => t.Id, id);
            var actualizacion = Builders<Tarea>.Update.Set(t => t.Completada, true);
            var resultado = _tareas.UpdateOne(filtro, actualizacion);
            return resultado.ModifiedCount > 0;
        }
    }
}
