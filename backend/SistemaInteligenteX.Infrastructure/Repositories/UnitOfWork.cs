using SistemaInteligenteX.Application.Interfaces;
using SistemaInteligenteX.Infrastructure.Context;

namespace SistemaInteligenteX.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> CommitAsync()
        { 
            return await _context.SaveChangesAsync();
        }
    }
}
