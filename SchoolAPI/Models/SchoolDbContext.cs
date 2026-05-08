using Microsoft.EntityFrameworkCore;

namespace SchoolAPI.Models
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
            : base(options)
        {
        }

        public DbSet<School> Schools { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ajouter les données de test
            modelBuilder.Entity<School>().HasData(
                new School
                {
                    Id = 1,
                    Name = "ENISo",
                    Sections = "IA, GTE, GMP",
                    Director = "Mr. Cherif",
                    Rating = 3.5,
                    WebSite = "https://www.eniso.rnu.tn"
                },
                new School
                {
                    Id = 2,
                    Name = "ENIM",
                    Sections = "Mécanique, Énergétique, Textile",
                    Director = "Dr. Ben Ali",
                    Rating = 3.8,
                    WebSite = "https://www.enim.rnu.tn"
                },
                new School
                {
                    Id = 3,
                    Name = "ENSI",
                    Sections = "Info",
                    Director = "Mohamed Ben Mohamed",
                    Rating = 4.0
                    // WebSite est null (pas de propriété)
                }
            );
        }
    }
}