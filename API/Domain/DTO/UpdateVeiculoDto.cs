using System.ComponentModel.DataAnnotations;

namespace meu_minimal_api.Domain.DTO
{
    public record UpdateVeiculoDto([Required] string Nome, [Required] string Montadora, [Required] int Ano);
}