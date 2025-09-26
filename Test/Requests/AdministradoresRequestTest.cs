using System.Net;
using System.Net.Http.Json;
using meu_minimal_api.Domain.DTO;
using meu_minimal_api.Infraestrutura.Db;
using Microsoft.Extensions.DependencyInjection;

namespace Test.Requests
{
    [TestClass]
    public class AdministradoresRequestTest : IDisposable
    {
        private readonly ApiWebApplicationFactory _factory;
        private HttpClient _client = default!;

        public AdministradoresRequestTest()
        {
            _factory = new ApiWebApplicationFactory();
        }

        [TestInitialize]
        public void Setup()
        {
            _client = _factory.CreateClient();

            using var scope = _factory.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DbContexto>();
            dbContext.Database.EnsureDeleted();
            dbContext.Database.EnsureCreated();

            dbContext.Administradores.Add(new meu_minimal_api.Domain.Entities.Administrador
            {
                Name = "Admin Teste Request",
                Username = "admin_request",
                Email = "request@teste.com",
                Password = BCrypt.Net.BCrypt.HashPassword("senha123"),
                Perfil = "admin"
            });
            dbContext.SaveChanges();
        }

        [TestMethod]
        public async Task PostLogin_ComCredenciaisCorretas_DeveRetornarOkComToken()
        {
            var loginDto = new LoginDto("admin_request", "senha123");

            var response = await _client.PostAsJsonAsync("/login", loginDto);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            var body = await response.Content.ReadAsStringAsync();
            Assert.IsTrue(body.Contains("token"));
        }

        [TestMethod]
        public async Task GetAdministradores_SemAutenticacao_DeveRetornarUnauthorized()
        {
            var response = await _client.GetAsync("/administradores");

            Assert.AreEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        public void Dispose()
        {
            _client.Dispose();
            _factory.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}