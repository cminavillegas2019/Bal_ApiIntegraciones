using Integraciones.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Azure.Core.HttpHeader;

namespace Integraciones.Infrastructure.Persistence
{
    public class IntegracionesContext : DbContext
    {
        public IntegracionesContext(DbContextOptions<IntegracionesContext> options) : base(options) { }
   
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<TipoRol> TipoRol { get; set; }
        public DbSet<LogEntry> Logs { get; set; }
        public DbSet<EstadosUsuarios> EstadosUsuarios { get; set; }
        public DbSet<Institucion> Instituciones { get; set; }
        public DbSet<CabeceraCarrera> CabeceraCarreras { get; set; }
        public DbSet<DetalleCarrera> DetalleCarreras { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Paralelo> Paralelos { get; set; }
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Ruta> Rutas { get; set; }
        public DbSet<RutaDetalle> RutaDetalle { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
       
            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<TipoRol>().ToTable("TipoRol");
            modelBuilder.Entity<EstadosUsuarios>().ToTable("EstadosUsuarios");
            modelBuilder.Entity<Institucion>().ToTable("Instituciones");
            modelBuilder.Entity<CabeceraCarrera>().ToTable("CabeceraCarreras");
            modelBuilder.Entity<DetalleCarrera>().ToTable("DetalleCarreras");
            modelBuilder.Entity<Ruta>().ToTable("Rutas");
            modelBuilder.Entity<RutaDetalle>().ToTable("RutaDetalle");

            modelBuilder.Entity<Usuario>().HasOne(u => u.TipoRol).WithMany(r => r.Usuarios).HasForeignKey(u => u.idTipoRol).OnDelete(DeleteBehavior.Restrict);

            // ------------------------------
            // Configurar Latitud y Longitud
            // ------------------------------
            modelBuilder.Entity<Institucion>().Property(i => i.Latitud).HasColumnType("decimal(9,6)");

            modelBuilder.Entity<Institucion>().Property(i => i.Longitud).HasColumnType("decimal(9,6)");

            // Relación CabeceraCarrera ↔ Detalles
            modelBuilder.Entity<CabeceraCarrera>()
                .HasMany(c => c.Detalles)
                .WithOne(d => d.Carrera)
                .HasForeignKey(d => d.idCarrera)
                .OnDelete(DeleteBehavior.Cascade);  // Borrar cabecera elimina detalles

            // Relación CabeceraCarrera ↔ Usuario (Chofer)
            modelBuilder.Entity<CabeceraCarrera>()
                .HasOne(c => c.Chofer)           // Cada carrera tiene un chofer
                .WithMany(u => u.Carreras)       // Cada chofer puede tener muchas carreras
                .HasForeignKey(c => c.idUsuarioChofer)  // La FK en CabeceraCarrera
                .OnDelete(DeleteBehavior.Restrict);     // Evita borrar chofer con carreras

            // Relación CabeceraCarrera ↔ Institucion
            modelBuilder.Entity<CabeceraCarrera>()
                .HasOne(c => c.Institucion)      // Cada carrera pertenece a una institución
                .WithMany(i => i.Carreras)       // Una institución puede tener muchas carreras
                .HasForeignKey(c => c.idInstitucion)    // La FK en CabeceraCarrera
                .OnDelete(DeleteBehavior.Restrict);     // Evita borrar institución con carreras


            modelBuilder.Entity<Alumno>().Property(i => i.Latitud).HasColumnType("decimal(9,6)");

            modelBuilder.Entity<Alumno>().Property(i => i.Longitud).HasColumnType("decimal(9,6)");

            modelBuilder.Entity<Alumno>(entity =>
            {
                entity.HasOne(a => a.Curso)
                      .WithMany(c => c.Alumnos)
                      .HasForeignKey(a => a.idCurso);

                entity.HasOne(a => a.Institucion)
                      .WithMany(i => i.Alumnos)
                      .HasForeignKey(a => a.idInstitucion);

                entity.HasOne(a => a.Paralelo)
                      .WithMany(p => p.Alumnos)
                      .HasForeignKey(a => a.idParalelo);

                entity.HasOne(a => a.Representante)
                      .WithMany(u => u.AlumnosRepresentados)
                      .HasForeignKey(a => a.idRepresentante);
            });



            // Relación ruta ↔ Detalles
            modelBuilder.Entity<Ruta>()
                .HasMany(c => c.Detalles)
                .WithOne(d => d.ruta)
                .HasForeignKey(d => d.idRuta)
                .OnDelete(DeleteBehavior.Cascade);  // Borrar ruta elimina detalles

            // Relación ruta ↔ Usuario (Chofer)
            modelBuilder.Entity<Ruta>()
                .HasOne(c => c.Chofer)           // Cada ruta tiene un chofer
                .WithMany(u => u.Rutas)       // Cada chofer puede tener muchas Rutas
                .HasForeignKey(c => c.idUsuarioChofer)  // La FK en ruta
                .OnDelete(DeleteBehavior.Restrict);     // Evita borrar chofer con rutas

            // Relación ruta ↔ Institucion
            modelBuilder.Entity<Ruta>()
                .HasOne(c => c.Institucion)      // Cada carrera pertenece a una institución
                .WithMany(i => i.Rutas)       // Una institución puede tener muchas carreras
                .HasForeignKey(c => c.idInstitucion)    // La FK en CabeceraCarrera
                .OnDelete(DeleteBehavior.Restrict);     // Evita borrar institución con carreras



                modelBuilder.Entity<RutaDetalle>()
                .HasOne(d => d.Alumno)
                .WithMany() // si no necesitas la colección de detalles en Alumno
                .HasForeignKey(d => d.idAlumno)
                .OnDelete(DeleteBehavior.Restrict); // evita borrar alumno si hay detalles

        }




    }
}
