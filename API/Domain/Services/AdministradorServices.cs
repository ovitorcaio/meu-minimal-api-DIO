using meu_minimal_api.Domain.DTO;
using meu_minimal_api.Domain.Entities;
using meu_minimal_api.Domain.Interfaces;
using meu_minimal_api.Infraestrutura.Db;
using Microsoft.EntityFrameworkCore;

namespace meu_minimal_api.Domain.Services
{
    public class AdministradorServices : IAdministradorServices
    {
        private readonly DbContexto _contexto;

        public AdministradorServices(DbContexto contexto)
        {
            _contexto = contexto;
        }

        public async Task<Administrador?> Login(LoginDto login)
        {
            var admin = await _contexto.Administradores.FirstOrDefaultAsync(a => a.Username == login.Username);

            if (admin is null || !BCrypt.Net.BCrypt.Verify(login.Password, admin.Password))
            {
                return null;
            }

            return admin;
        }

        public async Task<IEnumerable<AdministradorDto>> Listar()
        {
            return await _contexto.Administradores
                .Select(a => new AdministradorDto(
                    a.ID,
                    a.Name,
                    a.Username,
                    a.Email,
                    a.Perfil)).ToListAsync();
        }

        public async Task<Administrador?> Criar(CreateAdministradorDto adminDto)
        {
            if (await _contexto.Administradores.AnyAsync(a => a.Username == adminDto.Username || a.Email == adminDto.Email))
            {
                return null;
            }

            var admin = new Administrador
            {
                Name = adminDto.Name,
                Username = adminDto.Username,
                Email = adminDto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(adminDto.Password),
                Perfil = adminDto.Perfil
            };

            await _contexto.Administradores.AddAsync(admin);
            await _contexto.SaveChangesAsync();

            return admin;
        }
    }
}