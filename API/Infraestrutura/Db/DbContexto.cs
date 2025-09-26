using meu_minimal_api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace meu_minimal_api.Infraestrutura.Db;

public class DbContexto : DbContext
{
    public DbContexto(DbContextOptions<DbContexto> options) : base(options)
    {
    }

    public DbSet<Administrador> Administradores { get; set; }
    public DbSet<Veiculo> Veiculos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>().HasData(
            new Administrador {
                ID = 1,
                Name = "Admin Padrão",
                Username = "admin",
                Email = "admin@email.com",
                Password = "$2a$11$e7xoL6dV5heuzu8ExGHrXu.k6L/nk6Q2YLQTAuAOsB8EsNAfr.b/G",
                Perfil = "admin"
   });


    }
}
