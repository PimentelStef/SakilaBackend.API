using Microsoft.EntityFrameworkCore;
using SakilaBackend.API.Models;

namespace SakilaBackend.API.Data
{
    public class SakilaDbContext : DbContext
    {
        public SakilaDbContext(DbContextOptions<SakilaDbContext> options) : base(options)
        {
        }

        // --- Tables ---
        public DbSet<Actor> Actors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Film> Films { get; set; }
        public DbSet<FilmCategory> FilmCategories { get; set; }
        public DbSet<FilmActor> FilmActors { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Staff> Staffs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ============================
            // Fix for Cascade Path Error
            // ============================
            modelBuilder.Entity<FilmCategory>()
                .HasKey(fc => new { fc.FilmId, fc.CategoryId });

            modelBuilder.Entity<FilmCategory>()
                .HasOne(fc => fc.Film)
                .WithMany(f => f.FilmCategories)
                .HasForeignKey(fc => fc.FilmId)
                .OnDelete(DeleteBehavior.NoAction); // 👈 Prevent multiple cascade paths

            modelBuilder.Entity<FilmCategory>()
                .HasOne(fc => fc.Category)
                .WithMany(c => c.FilmCategories)
                .HasForeignKey(fc => fc.CategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            // --- Same fix for FilmActor ---
            modelBuilder.Entity<FilmActor>()
                .HasKey(fa => new { fa.FilmId, fa.ActorId });

            modelBuilder.Entity<FilmActor>()
                .HasOne(fa => fa.Film)
                .WithMany(f => f.FilmActors)
                .HasForeignKey(fa => fa.FilmId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<FilmActor>()
                .HasOne(fa => fa.Actor)
                .WithMany(a => a.FilmActors)
                .HasForeignKey(fa => fa.ActorId)
                .OnDelete(DeleteBehavior.NoAction);

            // ============================
            // Decimal Precision for Film
            // ============================
            modelBuilder.Entity<Film>(entity =>
            {
                entity.Property(f => f.RentalRate)
                      .HasPrecision(4, 2); // DECIMAL(4,2)

                entity.Property(f => f.ReplacementCost)
                      .HasPrecision(5, 2); // DECIMAL(5,2)
            });
        }
    }
}