using CidadaniaInteligenteX.Domain.Entities;

namespace SistemaInteligenteX.Domain.Interfaces
{
    public interface ICidadaoRepository
    {
        Task<Cidadao?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Cidadao>> ObterTodosAsync();
        Task AdicionarAsync(Cidadao cidadao);
        Task AtualizarAsync(Cidadao cidadao);
        Task RemoverAsync(Guid id);
    }
}
