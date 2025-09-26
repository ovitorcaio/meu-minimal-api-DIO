using meu_minimal_api.Domain.DTO;
using meu_minimal_api.Domain.Entities;
using meu_minimal_api.Domain.Services;
using meu_minimal_api.Infraestrutura.Db;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

namespace Test.Domain
{
    [TestClass]
    public class AdministradoresTest
    {
        private DbContexto _contexto = default!;
        private AdministradorServices _services = default!;
        private const string SenhaTeste = "senhaForte123";
        private string _senhaHash = default!;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<DbContexto>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _contexto = new DbContexto(options);
            _services = new AdministradorServices(_contexto);

            _senhaHash = BCrypt.Net.BCrypt.HashPassword(SenhaTeste);

            _contexto.Administradores.Add(new Administrador
            {
                Name = "Admin Teste",
                Username = "admin_teste",
                Email = "teste@email.com",
                Password = _senhaHash,
                Perfil = "admin"
            });
            _contexto.SaveChanges();
        }

        [TestMethod]
        public async Task Login_DeveRetornarAdministrador_QuandoCredenciaisCorretas()
        {
            var loginDto = new LoginDto("admin_teste", SenhaTeste);

            var result = await _services.Login(loginDto);

            Assert.IsNotNull(result, "O resultado do login não deveria ser nulo para credenciais corretas.");
            Assert.AreEqual("admin_teste", result.Username);
        }

        [TestMethod]
        public async Task Login_DeveRetornarNulo_QuandoSenhaIncorreta()
        {
            var loginDto = new LoginDto("admin_teste", "senhaErrada");

            var result = await _services.Login(loginDto);

            Assert.IsNull(result, "O resultado do login deveria ser nulo para senhas incorretas.");
        }

        [TestMethod]
        public async Task Login_DeveRetornarNulo_QuandoUsuarioNaoExiste()
        {
            var loginDto = new LoginDto("usuario_inexistente", "qualquerSenha");

            var result = await _services.Login(loginDto);

            Assert.IsNull(result, "O resultado do login deveria ser nulo para usuários inexistentes.");
        }

        [TestMethod]
        public async Task Listar_DeveRetornarTodosOsAdministradores()
        {
            var result = await _services.Listar();

            Assert.IsNotNull(result);
            var listaDeAdmins = result.ToList();
            Assert.AreEqual(1, listaDeAdmins.Count);
            Assert.AreEqual("admin_teste", listaDeAdmins[0].Username);
            Assert.IsInstanceOfType(listaDeAdmins[0], typeof(AdministradorDto));
        }

        [TestMethod]
        public async Task Criar_DeveAdicionarNovoAdministradorNoBanco()
        {
            var novoAdminDto = new CreateAdministradorDto("Novo Admin", "novo_admin", "novo@email.com", "123", "admin");

            var result = await _services.Criar(novoAdminDto);
            Assert.IsNotNull(result, "A criação de um administrador com dados únicos não deveria falhar.");

            var adminNoBanco = await _contexto.Administradores.FindAsync(result.ID);

            Assert.IsNotNull(adminNoBanco);
            Assert.AreEqual("novo_admin", adminNoBanco.Username);
            Assert.IsTrue(BCrypt.Net.BCrypt.Verify("123", adminNoBanco.Password));
        }

        [TestMethod]
        public async Task Criar_DeveRetornarNulo_QuandoUsernameJaExiste()
        {
            var adminDuplicadoDto = new CreateAdministradorDto("Outro Nome", "admin_teste", "outro@email.com", "senha", "admin");
            var contagemInicial = await _contexto.Administradores.CountAsync();

            var result = await _services.Criar(adminDuplicadoDto);
            var contagemFinal = await _contexto.Administradores.CountAsync();

            Assert.IsNull(result, "A criação de um administrador com username duplicado deveria retornar nulo.");
            Assert.AreEqual(contagemInicial, contagemFinal, "Nenhum administrador deveria ter sido adicionado ao banco de dados.");
        }
    }
}