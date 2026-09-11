using CapaEntidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class TransporteContext : DbContext
    {
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Socio> Socios { get; set; }
        public DbSet<Chofer> Choferes { get; set; }
        public DbSet<Autobuses> Autobuses { get; set; }
        public DbSet<Revision> Revisiones { get; set; }



        //esto crea la base de datos. usa el nombre TransporteDB por cualquier cosa
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=TransporteDB;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True");
        }





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           

            // Socio -> Usuarios (Choferes)
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Socio)
                .WithMany(s => s.Choferes)
                .HasForeignKey(u => u.IdSocio)
                .OnDelete(DeleteBehavior.Restrict);

            // Autobuses -> Usuario (Chofer)
            modelBuilder.Entity<Autobuses>()
                .HasOne(a => a.Chofer)
                .WithMany()
                .HasForeignKey(a => a.IdChofer)
                .OnDelete(DeleteBehavior.Restrict);

            // Autobuses -> Socio
            modelBuilder.Entity<Autobuses>()
                .HasOne(a => a.Socio)
                .WithMany()
                .HasForeignKey(a => a.IdSocio)
                .OnDelete(DeleteBehavior.Restrict);

            // Revisiones -> Autobuses
            modelBuilder.Entity<Revision>()
                .HasOne(r => r.Autobus)
                .WithMany()
                .HasForeignKey(r => r.CodigoBus)
                .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}
