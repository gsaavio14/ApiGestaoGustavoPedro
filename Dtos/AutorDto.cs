using System.ComponentModel.DataAnnotations;

namespace ApiGestaoProcessos.Dtos
{
    public class AutorDto
    {
        [Required(ErrorMessage = "O campo 'nome' é obrigatório")]
        public required string Nome { get; set; }

        [Required(ErrorMessage = "O campo 'nacionalidade' é obrigatório")]
        public required string Nacionalidade { get; set; }

        [Required]
        [Range(1, 5000, ErrorMessage = "Informe um ano de nascimento válido")]
        public int AnoNascimento { get; set; }

        public string? Biografia { get; set; }
    }
}