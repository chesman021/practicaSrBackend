using practicaSr.Models;

namespace practicaSr.Interfaz
{
    public interface IUParticipanteRepository
    {
        Task<IEnumerable<Participante>> GetAllAsync();
        Task<Participante?> GetByIdAsync(int id);
        Task<bool> AddAsync(Participante participante);
    }
}
