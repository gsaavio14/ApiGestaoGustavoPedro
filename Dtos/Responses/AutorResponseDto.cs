namespace ApiGestaoProcessos.Dtos.Responses
{
    public class AutorResponseDto
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Nacionalidade { get; set; } = string.Empty;

        public int AnoNascimento { get; set; }

        public string? Biografia { get; set; }
    }
}