using System.ComponentModel.DataAnnotations;

namespace ApiGestaoProcessos.Dtos
{
    public class LivroDto
    {
        [Required(ErrorMessage = "O campo 'titulo' é obrigatório")]
        public required string Titulo { get; set; }

        [Required(ErrorMessage = "O campo 'isbn' é obrigatório")]
        public required string Isbn { get; set; }

        [Required(ErrorMessage = "O campo 'editora' é obrigatório")]
        public required string Editora { get; set; }

        [Required]
        [Range(1, 5000, ErrorMessage = "Informe um ano de publicação válido")]
        public int AnoPublicacao { get; set; }

        // "DC" = depois de Cristo, "AC" = antes de Cristo
        [Required(ErrorMessage = "Informe a era: DC ou AC")]
        [RegularExpression("^(DC|AC)$", ErrorMessage = "A era deve ser DC ou AC")]
        public string Era { get; set; } = "DC";

        [Required(ErrorMessage = "O campo 'genero' é obrigatório")]
        public required string Genero { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "A quantidade de exemplares deve ser no mínimo 1")]
        public int QuantidadeTotal { get; set; }

        [Required(ErrorMessage = "O campo 'sinopse' é obrigatório")]
        [MinLength(10, ErrorMessage = "A sinopse deve ter no mínimo 10 caracteres")]
        public required string Sinopse { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Informe o autor")]
        public int AutorId { get; set; }
    }
}