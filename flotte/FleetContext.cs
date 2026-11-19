using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace flotte
{
    internal class FleetContext : DbContext
    {
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<Maintenance> Maintenances => Set<Maintenance>();
        public DbSet<Carburant> Carburants => Set<Carburant>();
        public DbSet<Voyages> Voyages => Set<Voyages>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Direction> Directions => Set<Direction>();

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            var databasePath = Path.Combine(AppContext.BaseDirectory, "fleet.db");
            options.UseSqlite($"Data Source={databasePath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Vehicle>(entity =>
            {
                entity.Property(v => v.Matricule).IsRequired();
                entity.Property(v => v.Marque).IsRequired();
                entity.Property(v => v.Modele).IsRequired();
                entity.HasIndex(v => v.Matricule).IsUnique();
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.Nom).IsRequired();
                entity.Property(u => u.Prenom).IsRequired();
                entity.Property(u => u.Email).IsRequired();
            });

            modelBuilder.Entity<Direction>(entity =>
            {
                entity.Property(d => d.Nom).IsRequired();
                entity.Property(d => d.Email).IsRequired();
            });
        }
    }
}
