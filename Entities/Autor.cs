using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiGestaoProcessos.Entities
{
    [Table("autores"), PrimaryKey(nameof(Id))]
    public class Autor
    {
        [Column("id_aut")]
        public int Id { get; set; }

        [Column("nome_aut")]
        public string Nome { get; set; } = string.Empty;

        [Column("nacionalidade_aut")]
        public string Nacionalidade { get; set; } = string.Empty;

        [Column("ano_nascimento_aut")]
        public int AnoNascimento { get; set; }

        [Column("biografia_aut")]
        public string? Biografia { get; set; }

        public ICollection<Livro>? Livros { get; set; }
    }
}