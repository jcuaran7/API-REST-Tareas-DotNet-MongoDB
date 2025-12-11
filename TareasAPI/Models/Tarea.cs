using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace TareasAPI.Models
{
    public class Tarea
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [MinLength(3, ErrorMessage = "La descripción debe tener al menos 3 caracteres")]
        [MaxLength(200, ErrorMessage = "La descripción no puede exceder 200 caracteres")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "La prioridad es obligatoria")]
        [RegularExpression("^(alta|media|baja)$", ErrorMessage = "La prioridad debe ser: alta, media o baja")]
        public string Prioridad { get; set; }

        [Required(ErrorMessage = "La fecha de creación es obligatoria")]
        public DateTime FechaCreacion { get; set; }

        public bool Completada { get; set; }
    }
}
