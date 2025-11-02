using CidadaniaInteligenteX.Domain.Entities;

namespace SistemaInteligenteX.Domain.Interfaces
{
    public interface IRequerimentoRepository
    {
        Task<Requerimento?> ObterPorIdAsync(Guid id);
        Task<IEnumerable<Requerimento>> ObterPorCidadaoAsync(Guid cidadaoId);
        Task AdicionarAsync(Requerimento requerimento);
        Task AtualizarAsync(Requerimento requerimento);
        Task RemoverAsync(Guid id);
    }
}
