using Microsoft.EntityFrameworkCore;
using AppLogin.Models;

namespace AppLogin.Data
{
    public class AppDBContext: DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options): base(options) { }
        
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Medicamento> Medicamentos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Modelo Usuario
            modelBuilder.Entity<Usuario>(tb =>
            {
                tb.HasKey(col => col.IdUsuario);
                tb.Property(col => col.IdUsuario)
                .UseIdentityColumn()
                .ValueGeneratedOnAdd();

                tb.Property(col => col.NombreCompleto).HasMaxLength(50);
                tb.Property(col => col.Correo).HasMaxLength(50);
                tb.Property(col => col.Clave).HasMaxLength(50);
                tb.Property(col => col.ImagenPerfil).HasMaxLength(50);
            });

            modelBuilder.Entity<Usuario>().ToTable("Usuario");

            //Modelo Medicamento
            // 🔹 Configuración de Medicamento
            modelBuilder.Entity<Medicamento>(tb =>
            {
                tb.HasKey(m => m.IdMedicamento);

                tb.Property(m => m.IdMedicamento)
                    .UseIdentityColumn()
                    .ValueGeneratedOnAdd();

                tb.Property(m => m.NombreMedicamento)
                    .HasMaxLength(100);

                tb.Property(m => m.PrincipioActivo)
                    .HasMaxLength(100);

                tb.Property(m => m.CodigoInterno)
                    .HasMaxLength(50);

                tb.Property(m => m.Lote)
                    .HasMaxLength(50);

                tb.Property(m => m.FechaVencimiento)
                    .HasMaxLength(20);

                tb.Property(m => m.PrecioCompra)
                    .HasColumnType("decimal(18,2)");

                tb.Property(m => m.PrecioVenta)
                    .HasColumnType("decimal(18,2)");

                tb.Property(m => m.Cantidad);

                tb.Property(m => m.LaboProveedor)
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Medicamento>().ToTable("Medicamento");
        }
    }
}
