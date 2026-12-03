using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiGestaoProcessos.Entities
{
    [Table("emprestimos"), PrimaryKey(nameof(Id))]
    public class Emprestimo
    {
        [Column("id_emp")]
        public int Id { get; set; }

        [Column("id_lei_emp")]
        public int LeitorId { get; set; }

        public virtual Leitor Leitor { get; set; } = null!;

        [Column("id_liv_emp")]
        public int LivroId { get; set; }

        public virtual Livro Livro { get; set; } = null!;

        [Column("data_emprestimo")]
        public DateTime DataEmprestimo { get; set; } = DateTime.Now;

        [Column("data_prevista_devolucao")]
        public DateTime DataPrevistaDevolucao { get; set; }

        [Column("data_efetiva_devolucao")]
        public DateTime? DataEfetivaDevolucao { get; set; }

        [Column("valor_multa", TypeName = "decimal(10,2)")]
        public decimal ValorMulta { get; set; }
    }
}