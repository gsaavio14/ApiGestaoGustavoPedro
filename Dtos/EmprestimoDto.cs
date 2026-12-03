using System.ComponentModel.DataAnnotations;

namespace ApiGestaoProcessos.Dtos
{
    public class EmprestimoDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Informe o leitor")]
        public int LeitorId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Informe o livro")]
        public int LivroId { get; set; }
    }

    public class EmprestimoUpdateDto
    {
        [Required(ErrorMessage = "A data prevista de devolução é obrigatória")]
        public DateOnly DataPrevistaDevolucao { get; set; }
    }
}