using Microsoft.EntityFrameworkCore;
using ProductosTest.Models;

namespace ProductosTest.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<TipoProducto> TipoProductos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de la tabla Tipo_Producto
            modelBuilder.Entity<TipoProducto>().ToTable("Tipo_Producto");
            modelBuilder.Entity<TipoProducto>().Property(t => t.Id).HasColumnName("id");
            modelBuilder.Entity<TipoProducto>().Property(t => t.Tipo).HasColumnName("tipo");

            // Configuración de la tabla Producto
            modelBuilder.Entity<Producto>().ToTable("Producto");
            modelBuilder.Entity<Producto>().Property(p => p.Id).HasColumnName("id");
            modelBuilder.Entity<Producto>().Property(p => p.IdTipo).HasColumnName("id_tipo");
            modelBuilder.Entity<Producto>().Property(p => p.Descripcion).HasColumnName("descripcion");
            modelBuilder.Entity<Producto>().Property(p => p.Valor).HasColumnName("valor");
            modelBuilder.Entity<Producto>().Property(p => p.Costo).HasColumnName("costo");
        }
    }
}