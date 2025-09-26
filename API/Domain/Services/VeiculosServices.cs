using meu_minimal_api.Domain.Entities;
using meu_minimal_api.Domain.DTO;
using meu_minimal_api.Domain.Interfaces;
using meu_minimal_api.Infraestrutura.Db;
using Microsoft.EntityFrameworkCore;

namespace meu_minimal_api.Domain.Services
{
    public class VeiculosServices : IVeiculosServices
    {
        private readonly DbContexto _contexto;

        public VeiculosServices(DbContexto contexto)
        {
            _contexto = contexto;
        }

        public async Task Adicionar(Veiculo veiculo)
        {
            await _contexto.Veiculos.AddAsync(veiculo);
            await _contexto.SaveChangesAsync();
        }

        public async Task<bool> Apagar(int id, string motivo)
        {
            var veiculo = await _contexto.Veiculos.FindAsync(id);
            if (veiculo is null) return false;

            veiculo.VigenciaFinal = DateTime.UtcNow;
            veiculo.MotivoExclusao = motivo;

            await _contexto.SaveChangesAsync();
            return true;
        }

        public async Task<Veiculo?> Atualizar(int id, UpdateVeiculoDto veiculoDto)
        {
            var veiculoNoDb = await _contexto.Veiculos.FindAsync(id);
            if (veiculoNoDb is null) return null;

            veiculoNoDb.Nome = veiculoDto.Nome;
            veiculoNoDb.Montadora = veiculoDto.Montadora;
            veiculoNoDb.Ano = veiculoDto.Ano;

            await _contexto.SaveChangesAsync();
            return veiculoNoDb;
        }

        public async Task<Veiculo?> BuscarPorId(int id)
        {
            var veiculo = await _contexto.Veiculos.FindAsync(id);
            if (veiculo != null && (veiculo.VigenciaFinal == null || veiculo.VigenciaFinal >= DateTime.UtcNow))
            {
                return veiculo;
            }
            return null;
        }

        public async Task<IEnumerable<Veiculo>> Buscar(string? nome, int? ano, bool incluirExcluidos = false)
        {
            IQueryable<Veiculo> query = _contexto.Veiculos;

            if (!incluirExcluidos)
            {
                query = query.Where(v => v.VigenciaFinal == null || v.VigenciaFinal >= DateTime.UtcNow);
            }

            if (!string.IsNullOrEmpty(nome))
            {
                query = query.Where(v => v.Nome.Contains(nome));
            }

            if (ano.HasValue)
            {
                query = query.Where(v => v.Ano == ano.Value);
            }

            return await query.ToListAsync();
        }
    }
}