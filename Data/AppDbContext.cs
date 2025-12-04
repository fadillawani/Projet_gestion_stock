using Microsoft.EntityFrameworkCore;
using Models;
namespace Data
{
    public class AppDbContext: DbContext
    {
        public DbSet<Article> Articles { get; set; }=null!;
        public DbSet<Approvisionnement> Approvisionnements { get; set; }=null!;
        public DbSet<Fournisseur> Fournisseurs { get; set; }=null!;





        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql("Host=127.0.0.1;Port=5432;Database=gestion_approvisionnement;Username=postgres;Password=fadil2006;Include Error Detail=true");
        
    }
    }
}