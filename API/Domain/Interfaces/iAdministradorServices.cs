using meu_minimal_api.Domain.DTO;
using meu_minimal_api.Domain.Entities;

namespace meu_minimal_api.Domain.Interfaces
{
    public interface IAdministradorServices
    {
        Task<Administrador?> Login(LoginDto login);
        Task<IEnumerable<AdministradorDto>> Listar();
        Task<Administrador?> Criar(CreateAdministradorDto adminDto);
    }
}