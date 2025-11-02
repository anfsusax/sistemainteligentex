using SistemaInteligenteX.Domain.Entities;

namespace SistemaInteligenteX.Application.Interfaces
{
    public interface ICidadaoRepository
    { 
        Task AddAsync(Cidadao cidadao);
        Task<Cidadao?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Cidadao>> ObterTodosAsync();
        Task AtualizarAsync(Cidadao cidadao);
        Task RemoverAsync(Cidadao cidadao);
        Task<Cidadao?> GetByCpfAsync(string cpf);
    }
}
