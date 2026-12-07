using Microsoft.EntityFrameworkCore;
using Vendinha.Models;

namespace Vendinha.Contexts
{
    public class VendinhaDbContext : DbContext
    {
        public static readonly string PastaBanco = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Vendinha");

        public static readonly string ConnectionString =
            "Data Source=" + Path.Combine(PastaBanco, "vendinha.db");

        private readonly string? connectionString;

        public VendinhaDbContext(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public VendinhaDbContext(DbContextOptions opt) : base(opt)
        {
        }

        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Divida> Dividas => Set<Divida>();

        public void CriarBanco()
        {
            Directory.CreateDirectory(PastaBanco);

            var caminho = Path.Combine(AppContext.BaseDirectory, "script.sql");
            var sql = File.ReadAllText(caminho);

            Database.ExecuteSqlRaw(sql);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var entityCliente = modelBuilder.Entity<Cliente>();

            entityCliente.ToTable("clientes");

            entityCliente.Property(c => c.Id).HasColumnName("id");
            entityCliente.Property(c => c.NomeCompleto).HasColumnName("nomecompleto");
            entityCliente.Property(c => c.Cpf).HasColumnName("cpf");
            entityCliente.Property(c => c.DataNascimento).HasColumnName("datanascimento");
            entityCliente.Property(c => c.Email).HasColumnName("email");
            entityCliente.HasKey(c => c.Id);
            entityCliente.HasIndex(c => c.Cpf).IsUnique();

            var entityDivida = modelBuilder.Entity<Divida>();

            entityDivida.ToTable("dividas");

            entityDivida.Property(d => d.Id).HasColumnName("id");
            entityDivida.Property(d => d.ClienteId).HasColumnName("clienteid");
            entityDivida.Property(d => d.Valor).HasColumnName("valor");
            entityDivida.Property(d => d.Paga).HasColumnName("paga");
            entityDivida.Property(d => d.DataCriacao).HasColumnName("datacriacao");
            entityDivida.Property(d => d.DataPagamento).HasColumnName("datapagamento");
            entityDivida.HasKey(d => d.Id);

            entityDivida.HasOne<Cliente>().WithMany(c => c.Dividas).HasForeignKey(d => d.ClienteId);

            base.OnModelCreating(modelBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!string.IsNullOrEmpty(connectionString))
            {
                optionsBuilder.UseSqlite(connectionString);
            }
            base.OnConfiguring(optionsBuilder);
        }
    }
}
