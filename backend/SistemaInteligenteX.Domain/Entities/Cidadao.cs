using SistemaInteligenteX.Domain.Common;

namespace SistemaInteligenteX.Domain.Entities
{
    public class Cidadao : EntityBase
    {
        public string Nome { get; private set; } = string.Empty;
        public string Cpf { get; private set; } = string.Empty;
        public DateTime DataNascimento { get; private set; }
        public Endereco Endereco { get; private set; } = default!;
        public List<Documento> Documentos { get; private set; } = new();

        private Cidadao() { }  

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
         
        public void AtualizarNome(string nome)
        {
            Nome = nome;
            AtualizarData();
        }

        public void AtualizarCpf(string cpf)
        {
            Cpf = cpf;
            AtualizarData();
        }

        public void AtualizarDataNascimento(DateTime dataNascimento)
        {
            DataNascimento = dataNascimento;
            AtualizarData();
        }
    }
}
