using FluentValidation;
using SistemaInteligenteX.Application.Commands.AtualizarCidadao;

namespace SistemaInteligenteX.Application.Validators
{
    public class UpdateCidadaoCommandValidator : AbstractValidator<UpdateCidadaoCommand>
    {
        public UpdateCidadaoCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O ID é obrigatório.");

            // Validações opcionais - apenas se o campo foi fornecido
            When(x => !string.IsNullOrWhiteSpace(x.Nome), () =>
            {
                RuleFor(x => x.Nome)
                    .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");
            });

            When(x => x.DataNascimento.HasValue, () =>
            {
                RuleFor(x => x.DataNascimento!.Value)
                    .LessThan(DateTime.Now).WithMessage("A data de nascimento deve ser anterior à data atual.");
            });

            // Validações do endereço - apenas se o objeto endereço foi fornecido
            When(x => x.Endereco != null, () =>
            {
                When(x => !string.IsNullOrWhiteSpace(x.Endereco!.Logradouro), () =>
                {
                    RuleFor(x => x.Endereco!.Logradouro)
                        .MaximumLength(200).WithMessage("O logradouro deve ter no máximo 200 caracteres.");
                });

                When(x => !string.IsNullOrWhiteSpace(x.Endereco!.Numero), () =>
                {
                    RuleFor(x => x.Endereco!.Numero)
                        .MaximumLength(20).WithMessage("O número deve ter no máximo 20 caracteres.");
                });

                When(x => !string.IsNullOrWhiteSpace(x.Endereco!.Bairro), () =>
                {
                    RuleFor(x => x.Endereco!.Bairro)
                        .MaximumLength(100).WithMessage("O bairro deve ter no máximo 100 caracteres.");
                });

                When(x => !string.IsNullOrWhiteSpace(x.Endereco!.Cidade), () =>
                {
                    RuleFor(x => x.Endereco!.Cidade)
                        .MaximumLength(100).WithMessage("A cidade deve ter no máximo 100 caracteres.");
                });

                When(x => !string.IsNullOrWhiteSpace(x.Endereco!.Estado), () =>
                {
                    RuleFor(x => x.Endereco!.Estado)
                        .Length(2).WithMessage("O estado deve ter exatamente 2 caracteres (UF).");
                });

                When(x => !string.IsNullOrWhiteSpace(x.Endereco!.Cep), () =>
                {
                    RuleFor(x => x.Endereco!.Cep)
                        .Matches(@"^\d{8}$").WithMessage("CEP deve conter exatamente 8 dígitos numéricos.");
                });
            });
        }
    }
}

