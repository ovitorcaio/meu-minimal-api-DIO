namespace meu_minimal_api.Domain.DTO;

public record AdministradorDto(
    int ID,
    string Name,
    string Username,
    string Email,
    string Perfil
);