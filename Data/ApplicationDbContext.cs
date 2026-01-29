using Microsoft.EntityFrameworkCore;
using practicaSr.Models;
namespace practicaSr.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Participante> participantes { get; set; }
    }
}
