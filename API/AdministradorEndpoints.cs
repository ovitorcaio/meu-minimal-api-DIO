using meu_minimal_api.Domain.DTO;
using meu_minimal_api.Domain.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;

namespace meu_minimal_api.Endpoints;

public static class AdministradorEndpoints
{
    public static void Map(WebApplication app)
    {
        var adminGroup = app.MapGroup("/administradores")
            .RequireAuthorization("Admin")
            .WithTags("Administradores");

        adminGroup.MapGet("/", async (IAdministradorServices services) =>
        {
            var administradores = await services.Listar();
            return Results.Ok(administradores);
        }).WithDisplayName("Listar Administradores");

        adminGroup.MapPost("/", async (CreateAdministradorDto adminDto, IAdministradorServices services) =>
        {
            var novoAdmin = await services.Criar(adminDto);
            return novoAdmin is not null
                ? Results.Created($"/administradores/{novoAdmin.ID}", novoAdmin)
                : Results.Conflict("Usuário ou e-mail já cadastrado.");
        }).WithDisplayName("Criar Administrador");
    }
}