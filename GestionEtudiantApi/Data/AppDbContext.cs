using GestionEtudiant.Models;
using Microsoft.EntityFrameworkCore;

namespace APIREST.Data
{
    public class AppDbContext : DbContext
    {
 
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Etudiant> Etudiants { get; set; }
    }
}
