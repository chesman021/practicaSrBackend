using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace practicaSr.Models
{
    [Table("participante")]
    public class Participante
    {
        [Key]
        public int id_participante { get; set; }
        [Required, MaxLength(150)]
        public string compania { get; set; } = null!;
        [Required, MaxLength(25)]
        public string cedula { get; set; } = null!;
        [Required, MaxLength(254)]
        public string nombre { get; set; } = null!;
        [Required, MaxLength(254)]
        public string titulo { get; set; } = null!;
        [Required, MaxLength(150)]
        public string correo { get; set; } = null!;
        [Required, MaxLength(16)]
        public string telefono { get; set; } = null!;
    }
}
