using CidadaniaInteligenteX.Domain.Common;

namespace CidadaniaInteligenteX.Domain.Entities
{
    public class Requerimento : EntityBase
    {
        public Guid CidadaoId { get; private set; }
        public string TipoServico { get; private set; } = string.Empty;
        public string Status { get; private set; } = "Pendente";
        public string Descricao { get; private set; } = string.Empty;

        private Requerimento() { }

        public Requerimento(Guid cidadaoId, string tipoServico, string descricao)
        {
            CidadaoId = cidadaoId;
            TipoServico = tipoServico;
            Descricao = descricao;
        }

        public void AtualizarStatus(string novoStatus)
        {
            Status = novoStatus;
            AtualizarData();
        }
    }
}
