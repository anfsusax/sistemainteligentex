using CidadaniaInteligenteX.Domain.Common;
using SistemaInteligenteX.Domain.Enums;

namespace CidadaniaInteligenteX.Domain.Entities
{
    public class Documento : EntityBase
    {
        public TipoDocumento Tipo { get; private set; }
        public string Numero { get; private set; } = string.Empty;
        public DateTime DataEmissao { get; private set; }

        public Documento(TipoDocumento tipo, string numero, DateTime dataEmissao)
        {
            Tipo = tipo;
            Numero = numero;
            DataEmissao = dataEmissao;
        }
    }
}
