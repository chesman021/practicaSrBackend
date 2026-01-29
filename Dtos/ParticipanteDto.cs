using System.ComponentModel.DataAnnotations;

namespace practicaSr.Dtos
{
    public class ParticipanteDto
    {
        public string compania { get; set; } = null!;
        public string cedula { get; set; } = null!;
        public string nombre { get; set; } = null!;
        public string titulo { get; set; } = null!;
        public string correo { get; set; } = null!;
        public string telefono { get; set; } = null!;
    }
}
