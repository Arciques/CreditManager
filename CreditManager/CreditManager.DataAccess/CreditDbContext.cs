using CreditManager.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreditManager.DataAccess
{
    public class CreditDbContext : DbContext
    {
        public CreditDbContext()
        {
        }

        public CreditDbContext(DbContextOptions<CreditDbContext> options) : base(options) { }

        public DbSet<Credito> Creditos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    string conexionDB = $"Filename={ConexionDB.DevolverRuta("CreditManagerDB.db")}";
        //    optionsBuilder.UseSqlite(conexionDB);
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Créditos
            modelBuilder.Entity<Credito>(entity =>
            {
                entity.HasKey(c => c.CreditoID);
                entity.Property(c => c.CreditoID).IsRequired().ValueGeneratedOnAdd();
                entity.HasIndex(c => c.FechaRegistro);
                entity.HasIndex(c => c.Estatus);
                entity.HasIndex(c => new { c.Estatus, c.FechaFinal });

                entity.HasOne(c => c.Cliente)
                      .WithMany(c => c.Creditos)
                      .HasForeignKey(c => c.ClienteID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Usuario)
                      .WithMany(u => u.Creditos)
                      .HasForeignKey(c => c.UsuarioID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(c => c.Pagos)
                      .WithOne(p => p.Credito)
                      .HasForeignKey(p => p.CreditoID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Clientes
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(col => col.ClienteID);
                entity.Property(col => col.ClienteID).IsRequired().ValueGeneratedOnAdd();
                entity.HasIndex(c => c.Activo);
                entity.HasIndex(c => c.Nombre);
                entity.HasIndex(c => new { c.Nombre, c.ApellidoPaterno, c.ApellidoMaterno });
            });

            // Usuarios
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(u => u.UsuarioID);
                entity.Property(u => u.UsuarioID).ValueGeneratedOnAdd();
                entity.HasIndex(u => new { u.Username, u.Password});
            });

            // Pagos
            modelBuilder.Entity<Pago>(entity =>
            {
                entity.HasKey(p => p.PagoID);
                entity.Property(p => p.PagoID).ValueGeneratedOnAdd();
                entity.HasIndex(p => new { p.CreditoID, p.FechaCompromiso });
                entity.HasIndex(p => new { p.CreditoID, p.Estatus });
                entity.HasIndex(p => p.CreditoID);
                entity.HasIndex(p => p.Estatus);
                entity.HasIndex(p => p.FechaPago);
                entity.HasIndex(p => p.FechaCompromiso);
            });
        }
    }
}
