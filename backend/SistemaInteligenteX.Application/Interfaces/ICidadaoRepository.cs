using CidadaniaInteligenteX.Domain.Entities;

namespace CidadaniaInteligenteX.Application.Interfaces
{
    public interface ICidadaoRepository
    {
        Task AddAsync(Cidadao cidadao);
        Task<Cidadao?> GetByCpfAsync(string cpf);
        Task<Cidadao?> ObterPorIdAsync(Guid id);
    }
}
