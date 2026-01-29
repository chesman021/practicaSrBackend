using Microsoft.EntityFrameworkCore;
using practicaSr.Data;
using practicaSr.Interfaz;
using practicaSr.Models;

namespace practicaSr.Repository
{
    public class ParticipanteRepository : IUParticipanteRepository
    {
        private readonly ApplicationDbContext _context;

        public ParticipanteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Participante>> GetAllAsync() => await _context.participantes.ToListAsync();

        public async Task<Participante?> GetByIdAsync(int id) => await _context.participantes.FindAsync(id);

        public async Task<bool> AddAsync(Participante participante)
        {
            await _context.participantes.AddAsync(participante);
            // El repositorio guarda los cambios internamente
            return await _context.SaveChangesAsync() > 0;
        }

    }
}
