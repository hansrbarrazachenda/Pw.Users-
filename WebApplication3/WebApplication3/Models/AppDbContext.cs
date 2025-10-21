using Microsoft.EntityFrameworkCore;

namespace UsuariosWebEFCore.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<Usuario> Usuarios { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 🔒 Evita correos repetidos
            modelBuilder.Entity<Usuario>()
                        .HasIndex(u => u.Correo)
                        .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }
}