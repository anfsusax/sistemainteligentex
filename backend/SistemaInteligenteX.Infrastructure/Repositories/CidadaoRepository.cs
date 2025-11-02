using CidadaniaInteligenteX.Application.Interfaces;
using CidadaniaInteligenteX.Domain.Entities;
using CidadaniaInteligenteX.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace CidadaniaInteligenteX.Infrastructure.Repositories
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
            await _context.SaveChangesAsync();
        }

        public async Task<Cidadao?> GetByCpfAsync(string cpf)
        {
            return await _context.Cidadaos.FirstOrDefaultAsync(c => c.Cpf == cpf);
        }

        public async Task<Cidadao?> ObterPorIdAsync(Guid id)
        {
            return await _context.Cidadaos.FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
