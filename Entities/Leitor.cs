using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiGestaoProcessos.Entities
{
    [Table("leitores"), PrimaryKey(nameof(Id))]
    public class Leitor
    {
        [Column("id_lei")]
        public int Id { get; set; }

        [Column("nome_lei")]
        public string Nome { get; set; } = string.Empty;

        [Column("cpf_lei")]
        public string Cpf { get; set; } = string.Empty;

        [Column("email_lei")]
        public string Email { get; set; } = string.Empty;

        [Column("telefone_lei")]
        public string Telefone { get; set; } = string.Empty;

        public ICollection<Emprestimo>? Emprestimos { get; set; }
    }
}