using SistemaInteligenteX.Application.Interfaces;
using SistemaInteligenteX.Domain.Entities;
using SistemaInteligenteX.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace SistemaInteligenteX.Infrastructure.Repositories
{
    public class CidadaoRepository : ICidadaoRepository
    {
        private readonly AppDbContext _context;

        public CidadaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Cidadao cidadao)
        {
            await _context.Cidadaos.AddAsync(cidadao);
        }

        public async Task<Cidadao?> ObterPorIdAsync(Guid id)
        {
            return await _context.Cidadaos
                .Include(c => c.Documentos)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Cidadao>> ObterTodosAsync()
        {
            return await _context.Cidadaos
                .Include(c => c.Documentos)
                .ToListAsync();
        }

        public Task AtualizarAsync(Cidadao cidadao)
        {
            _context.Cidadaos.Update(cidadao);
            return Task.CompletedTask;
        }

        public Task RemoverAsync(Cidadao cidadao)
        {
            _context.Cidadaos.Remove(cidadao);
            return Task.CompletedTask;
        }

        public async Task<Cidadao?> GetByCpfAsync(string cpf)
        {
            return await _context.Cidadaos
                .Include(c => c.Documentos)
                .FirstOrDefaultAsync(c => c.Cpf == cpf);
        }
    }
}
