using Microsoft.EntityFrameworkCore;

namespace SaiyaGymWeb.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<MetodoPago> MetodosPago { get; set; }
        public DbSet<Membresia> Membresias { get; set; }
        public DbSet<Maquina> Maquinas { get; set; }
        public DbSet<Entrenador> Entrenadores { get; set; }
        public DbSet<Administrador> Administradores { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Horario> Horarios { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }
        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map key entities to exact table names (singular/plural as per DB diagram)
            modelBuilder.Entity<Administrador>().ToTable("Administrador");
            modelBuilder.Entity<Entrenador>().ToTable("Entrenadores");
            modelBuilder.Entity<Cliente>().ToTable("Clientes");
            modelBuilder.Entity<Maquina>().ToTable("Maquinas");
            modelBuilder.Entity<Producto>().ToTable("Productos");
            modelBuilder.Entity<Inscripcion>().ToTable("Inscripciones");
            modelBuilder.Entity<Asistencia>().ToTable("Asistencias");
            modelBuilder.Entity<Rol>().ToTable("Roles");
            modelBuilder.Entity<MetodoPago>().ToTable("MetodosPago");
            modelBuilder.Entity<Membresia>().ToTable("Membresias");
            modelBuilder.Entity<Pago>().ToTable("Pagos");
            modelBuilder.Entity<Horario>().ToTable("Horarios");

            // Ensure column mappings for Cliente and Administrador are respected (attributes applied)
            // Explicit column mappings for Cliente to match DB column names (case-insensitive on SQL Server)
            modelBuilder.Entity<Cliente>().Property(c => c.Usuario).HasColumnName("Usuario");
            modelBuilder.Entity<Cliente>().Property(c => c.Password).HasColumnName("Password");
            modelBuilder.Entity<Cliente>().Property(c => c.Nombres).HasColumnName("Nombres");
            modelBuilder.Entity<Cliente>().Property(c => c.Apellidos).HasColumnName("Apellidos");
            modelBuilder.Entity<Cliente>().Property(c => c.Telefono).HasColumnName("Telefono");
            modelBuilder.Entity<Cliente>().Property(c => c.FechaRegistro).HasColumnName("FechaRegistro");
            modelBuilder.Entity<Cliente>().Property(c => c.EntrenadorId).HasColumnName("EntrenadorId");
            modelBuilder.Entity<Cliente>().Property(c => c.RolId).HasColumnName("RolId");

            // If Inscripcion has computed column EstadoVigencia
            modelBuilder.Entity<Inscripcion>()
                .Property(i => i.EstadoVigencia)
                .HasComputedColumnSql("(CASE WHEN FechaFin >= CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END)", stored: false);

            // Configure relation: Cliente.EntrenadorId -> Entrenador.EntreadorId
            modelBuilder.Entity<Cliente>()
                .HasOne(c => c.Entrenador)
                .WithMany(e => e.Clientes)
                .HasForeignKey(c => c.EntrenadorId)
                .HasConstraintName("FK_Clientes_Entrenadores_EntrenadorId");
        }
    }
}
