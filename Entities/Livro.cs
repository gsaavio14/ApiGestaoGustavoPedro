using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiGestaoProcessos.Entities
{
    [Table("livros"), PrimaryKey(nameof(Id))]
    public class Livro
    {
        [Column("id_liv")]
        public int Id { get; set; }

        [Column("titulo_liv")]
        public string Titulo { get; set; } = string.Empty;

        [Column("isbn_liv")]
        public string Isbn { get; set; } = string.Empty;

        [Column("editora_liv")]
        public string Editora { get; set; } = string.Empty;

        // Ano negativo = antes de Cristo (a.C.)
        [Column("ano_publicacao_liv")]
        public int AnoPublicacao { get; set; }

        [Column("genero_liv")]
        public string Genero { get; set; } = string.Empty;

        [Column("quantidade_total_liv")]
        public int QuantidadeTotal { get; set; }

        [Column("quantidade_disponivel_liv")]
        public int QuantidadeDisponivel { get; set; }

        [Column("sinopse_liv")]
        public string? Sinopse { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;


        [Column("id_aut_liv")]
        public int? AutorId { get; set; }

        public virtual Autor? Autor { get; set; }

        public ICollection<Emprestimo>? Emprestimos { get; set; }
    }
}