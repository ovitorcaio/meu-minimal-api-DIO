using System.Text;
using meu_minimal_api.Domain.DTO;
using meu_minimal_api.Domain.Entities;
using meu_minimal_api.Services;
using meu_minimal_api.Domain.Interfaces;
using meu_minimal_api.Infraestrutura.Db;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using BCrypt.Net;
using meu_minimal_api.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Registro de Veículos API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
            new string[] {}
        }
    });
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DbContexto>(options => 
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IVeiculosServices, meu_minimal_api.Domain.Services.VeiculosServices>();
builder.Services.AddScoped<IAdministradorServices, meu_minimal_api.Domain.Services.AdministradorServices>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("admin"));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/login", [AllowAnonymous] async (LoginDto login, IAdministradorServices services, IConfiguration configuration) => {
    
    var admin = await services.Login(login);
    if (admin is null)
        return Results.Unauthorized();
    
    var token = TokenService.GenerateToken(admin, configuration);
    return Results.Ok(new { token });
})
.WithDisplayName("Login")
.WithTags("Autenticação");

app.MapGet("/", [AllowAnonymous] () => {
    var html = """
        <html>
            <head>
                <meta charset="UTF-8">
                <title>API de Registro de Veículos</title>
            </head>
            <body>
                <h1>Bem-vindo à API de Registro de Veículos</h1>
                <p>A documentação interativa da API está disponível no Swagger UI.</p>
                <p><a href="/swagger">Acessar Swagger UI</a></p>
            </body>
        </html>
    """;
    return Results.Content(html, "text/html; charset=utf-8");
})
.ExcludeFromDescription();

AdministradorEndpoints.Map(app);

var veiculosGroup = app.MapGroup("/veiculos")
    .RequireAuthorization()
    .WithTags("Veículos");

veiculosGroup.MapGet("/buscar", async (IVeiculosServices services, string? nome, int? ano, bool incluirExcluidos = false) =>
    Results.Ok(await services.Buscar(nome, ano, incluirExcluidos)))
    .WithDisplayName("Buscar Veículos por Filtro");

veiculosGroup.MapGet("/{id:int}", async (int id, IVeiculosServices services) => 
{
    var veiculo = await services.BuscarPorId(id);
    return veiculo is not null ? Results.Ok(veiculo) : Results.NotFound();
})
.WithDisplayName("Buscar Veículo por ID");

veiculosGroup.MapPost("/adicionar", async (CreateVeiculoDto veiculoDto, IVeiculosServices services) => 
{
    var veiculo = new Veiculo
    {
        Nome = veiculoDto.Nome,
        Montadora = veiculoDto.Montadora,
        Ano = veiculoDto.Ano,
        VigenciaInicial = veiculoDto.VigenciaInicial
    };

    await services.Adicionar(veiculo);
    return Results.Created($"/veiculos/{veiculo.Id}", veiculo);
})
.WithDisplayName("Adicionar Veículo");

veiculosGroup.MapPut("/{id:int}", async (int id, UpdateVeiculoDto veiculoDto, IVeiculosServices services) =>
{
    var veiculoAtualizado = await services.Atualizar(id, veiculoDto);
    return veiculoAtualizado is not null ? Results.Ok(veiculoAtualizado) : Results.NotFound();
})
.WithDisplayName("Alterar Veículo");

veiculosGroup.MapDelete("/{id:int}", async (int id, string motivo, IVeiculosServices services) => 
    await services.Apagar(id, motivo) ? Results.NoContent() : Results.NotFound())
    .WithDisplayName("Excluir Veículo");

app.Run();
