using CidadaniaInteligenteX.Domain.Entities;
using CidadaniaInteligenteX.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using SistemaInteligenteX.Domain.Interfaces;

namespace CidadaniaInteligenteX.Infrastructure.Repositories
{
    public class CidadaoRepository : ICidadaoRepository
    {
        private readonly AppDbContext _context;

        public CidadaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AdicionarAsync(Cidadao cidadao)
        {
            await _context.Cidadaos.AddAsync(cidadao);
        }

        public Task AtualizarAsync(Cidadao cidadao)
        {
            throw new NotImplementedException();
        }

        public async Task<Cidadao?> ObterPorCpfAsync(string cpf)
        {
            return await _context.Cidadaos
                .Include(c => c.Endereco)
                .FirstOrDefaultAsync(c => c.Cpf == cpf);
        }

        public Task<Cidadao?> ObterPorIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Cidadao>> ObterTodosAsync()
        {
            throw new NotImplementedException();
        }

        public Task RemoverAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
