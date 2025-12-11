using MongoDB.Driver;

namespace TareasAPI.Models
{
    public class MongoContext
    {
        private readonly IMongoDatabase _database;

        public MongoContext()
        {
            var client = new MongoClient("mongodb://localhost:27017");
            _database = client.GetDatabase("Tareas");
        }

        public IMongoCollection<Tarea> Tareas => _database.GetCollection<Tarea>("Result");
    }
}
