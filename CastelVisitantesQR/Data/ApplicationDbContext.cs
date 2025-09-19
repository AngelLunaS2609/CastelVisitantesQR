using CastelVisitantesQR.Models;
using Microsoft.EntityFrameworkCore;

namespace CastelVisitantesQR.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        // Define your DbSets (tables) here
        public DbSet<Visitantes> Visitantes { get; set; }
    }
}
