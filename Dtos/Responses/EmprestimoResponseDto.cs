namespace ApiGestaoProcessos.Dtos.Responses
{
    public class EmprestimoResponseDto
    {
        public int Id { get; set; }

        public DateTime DataEmprestimo { get; set; }

        public DateTime DataPrevistaDevolucao { get; set; }

        public DateTime? DataEfetivaDevolucao { get; set; }

        public decimal ValorMulta { get; set; }

        public string Situacao { get; set; } = string.Empty;

        public LeitorResponseDto? Leitor { get; set; }

        public LivroResponseDto? Livro { get; set; }
    }
}