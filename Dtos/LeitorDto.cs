using System.ComponentModel.DataAnnotations;

namespace ApiGestaoProcessos.Dtos
{
    public class LeitorDto : IValidatableObject
    {
        [Required(ErrorMessage = "O campo 'nome' é obrigatório")]
        [MinLength(3, ErrorMessage = "O nome deve ter no mínimo 3 caracteres")]
        public required string Nome { get; set; }

        [Required(ErrorMessage = "O campo 'cpf' é obrigatório")]
        public required string Cpf { get; set; }

        [Required(ErrorMessage = "O campo 'email' é obrigatório")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "O campo 'telefone' é obrigatório")]
        public required string Telefone { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!CpfValido(SomenteNumeros(Cpf)))
            {
                yield return new ValidationResult("Informe um CPF válido", [nameof(Cpf)]);
            }

            var telefone = SomenteNumeros(Telefone);

            if (telefone.Length is not (10 or 11))
            {
                yield return new ValidationResult(
                    "O telefone deve ter 10 ou 11 números (com DDD)",
                    [nameof(Telefone)]
                );
            }
        }

        private static string SomenteNumeros(string? valor)
        {
            return new string((valor ?? string.Empty).Where(char.IsDigit).ToArray());
        }

        // Confere os 2 dígitos verificadores do CPF
        private static bool CpfValido(string cpf)
        {
            if (cpf.Length != 11 || cpf.Distinct().Count() == 1)
            {
                return false;
            }

            for (var tamanho = 9; tamanho <= 10; tamanho++)
            {
                var soma = 0;

                for (var i = 0; i < tamanho; i++)
                {
                    soma += (cpf[i] - '0') * (tamanho + 1 - i);
                }

                var digito = (soma * 10) % 11;

                if (digito == 10)
                {
                    digito = 0;
                }

                if (digito != cpf[tamanho] - '0')
                {
                    return false;
                }
            }

            return true;
        }
    }
}