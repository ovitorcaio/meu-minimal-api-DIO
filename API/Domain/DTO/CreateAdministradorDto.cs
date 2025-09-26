using System.ComponentModel.DataAnnotations;

namespace meu_minimal_api.Domain.DTO
{
    public record CreateAdministradorDto(
        [Required][StringLength(100)] string Name,
        [Required][StringLength(20)] string Username,
        [Required][EmailAddress][StringLength(100)] string Email,
        [Required] string Password,
        [Required][StringLength(30)] string Perfil
    );
}