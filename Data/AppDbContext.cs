using Microsoft.EntityFrameworkCore;
using NDD.Models;

namespace NDD.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Gestor> Gestores { get; set; }
        public DbSet<TerceiroSetor> TerceirosSetores { get; set; }
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<DocumentoTemp> Temporarios { get; set; }
        public DbSet<DocumentoDef> Definitivos { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<Usuario>().ToTable("Entidades");
            modelBuilder.Entity<Usuario>().ToTable("Documentos");

            modelBuilder.Entity<Documento>()
            .Property(d => d.TipoDocumento)
            .HasConversion<string>();


            modelBuilder.Entity<DocumentoDef>()
            .Property(d => d.TipoArquivo)
            .HasConversion<string>();
        }
    }
}
