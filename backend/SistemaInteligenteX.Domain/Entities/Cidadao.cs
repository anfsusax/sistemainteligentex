using CidadaniaInteligenteX.Domain.Common;

namespace CidadaniaInteligenteX.Domain.Entities
{
    public class Cidadao : EntityBase
    {
        public string Nome { get; private set; } = string.Empty;
        public string Cpf { get; private set; } = string.Empty;
        public DateTime DataNascimento { get; private set; }
        public Endereco Endereco { get; private set; } = default!;
        public List<Documento> Documentos { get; private set; } = new();

        private Cidadao() { } // EF Core requer construtor vazio

        public Cidadao(string nome, string cpf, DateTime dataNascimento, Endereco endereco)
        {
            Nome = nome;
            Cpf = cpf;
            DataNascimento = dataNascimento;
            Endereco = endereco;
        }

        public void AdicionarDocumento(Documento doc)
        {
            Documentos.Add(doc);
            AtualizarData();
        }

        public void AtualizarEndereco(Endereco novoEndereco)
        {
            Endereco = novoEndereco;
            AtualizarData();
        }
    }
}
