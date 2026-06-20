using Examen.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Examen.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Envio> Envios { get; set; }
        public DbSet<Exportacion> Exportaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Envio>(entity =>
             {
                 entity.HasKey(e => e.IdEnvio);
                 entity.HasIndex(e => e.CodigoEnvio).IsUnique();

                 entity.Property(e => e.Remitente).HasMaxLength(150).IsRequired();
                 entity.Property(e => e.Destinatario).HasMaxLength(150).IsRequired();
                 entity.Property(e => e.CiudadOrigen).HasMaxLength(80).IsRequired();
                 entity.Property(e => e.CiudadDestino).HasMaxLength(80).IsRequired();
                 entity.Property(e => e.Peso).HasColumnType("decimal(8,2)").IsRequired();
                 entity.Property(e => e.Costo).HasColumnType("decimal(10,2)").IsRequired();
                 entity.Property(e => e.Estado).HasMaxLength(20).IsRequired();
                 entity.Property(e => e.FechaRegistro).HasDefaultValueSql("GETDATE()");
             });

            modelBuilder.Entity<Exportacion>(entity =>
            {
                entity.HasKey(e => e.IdExportacion); // clave primaria
                entity.Property(e => e.Estado).HasMaxLength(20).IsRequired();
                entity.Property(e => e.RutaArchivo).HasMaxLength(255);
            });
        }
    }
}
