using API_gest_visiteur.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace API_gest_visiteur.Data
{
    public class Appdbcontext : DbContext
    {
        public Appdbcontext(DbContextOptions<Appdbcontext> options)
           : base(options) { }

        public DbSet<Mvisiteur> Visiteurs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Mvisiteur>(entity =>
            {
                entity.ToTable("visiteur");
                entity.HasKey(v => v.Id_visiteur);
                entity.Property(v => v.Id_visiteur)
                      .HasColumnName("id_visiteur")
                      .UseIdentityColumn();
                entity.Property(v => v.Nom)
                      .HasColumnName("nom")
                      .IsRequired()
                      .HasMaxLength(100);
                entity.Property(v => v.Nombre_jours)
                 .HasColumnName("nombre_jours")
                 .IsRequired();
                entity.Property(v => v.Tarif_journalier)
                      .HasColumnName("tarif_journalier")
                      .HasColumnType("decimal(10,2)")
                      .IsRequired();
            });

        }   
    }
}

