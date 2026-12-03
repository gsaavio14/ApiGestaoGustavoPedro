namespace ApiGestaoProcessos.Dtos.Responses
{
    public class LivroResponseDto
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Isbn { get; set; } = string.Empty;

        public string Editora { get; set; } = string.Empty;

        public int AnoPublicacao { get; set; }

        public string Era { get; set; } = "DC";

        public string Genero { get; set; } = string.Empty;

        public int QuantidadeTotal { get; set; }

        public int QuantidadeDisponivel { get; set; }

        public string Disponibilidade { get; set; } = string.Empty;

        public string? Sinopse { get; set; }

        public DateTime CreatedAt { get; set; }

        public AutorResponseDto? Autor { get; set; }
    }
}