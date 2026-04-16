using Ejercicio1puntonet.Models;
using Microsoft.EntityFrameworkCore;

namespace Ejercicio1puntonet.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Pais> Paises => Set<Pais>();
        public DbSet<Confederacion> Confederaciones => Set<Confederacion>();
        public DbSet<Deporte> Deportes => Set<Deporte>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Pais>()
                .HasOne(p => p.Confederacion)
                .WithMany(c => c.Paises)
                .HasForeignKey(p => p.ConfederacionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pais>()
                .HasOne(p => p.Deporte)
                .WithMany(d => d.Paises)
                .HasForeignKey(p => p.DeporteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Confederacion>().HasData(
                new Confederacion { Id = 1, Nombre = "UEFA" },
                new Confederacion { Id = 2, Nombre = "CONMEBOL" },
                new Confederacion { Id = 3, Nombre = "CONCACAF" }
            );

            modelBuilder.Entity<Deporte>().HasData(
                new Deporte { Id = 1, Nombre = "Futbol" },
                new Deporte { Id = 2, Nombre = "Basquet" },
                new Deporte { Id = 3, Nombre = "Rugby" }
            );

            modelBuilder.Entity<Pais>().HasData(
                new Pais { Id = 1, Nombre = "Argentina", FechaFundacion = new DateTime(1816, 7, 9), ConfederacionId = 2, DeporteId = 1 },
                new Pais { Id = 2, Nombre = "Espana", FechaFundacion = new DateTime(1479, 1, 1), ConfederacionId = 1, DeporteId = 1 },
                new Pais { Id = 3, Nombre = "Mexico", FechaFundacion = new DateTime(1821, 9, 27), ConfederacionId = 3, DeporteId = 1 }
            );
        }
    }
}
