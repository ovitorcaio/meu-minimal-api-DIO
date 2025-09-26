using meu_minimal_api.Domain.Entities;
using meu_minimal_api.Domain.DTO;

namespace meu_minimal_api.Domain.Interfaces
{
    // Renomeando para seguir a convenção de interfaces (IVeiculosServices)
    // e usando a palavra-chave 'interface'
    public interface IVeiculosServices
    {
        Task<IEnumerable<Veiculo>> Buscar(string? nome, int? ano, bool incluirExcluidos = false);
        Task<Veiculo?> BuscarPorId(int id);
        Task Adicionar(Veiculo veiculo);
        Task<Veiculo?> Atualizar(int id, UpdateVeiculoDto veiculo);
        Task<bool> Apagar(int id, string motivo);
    }
}