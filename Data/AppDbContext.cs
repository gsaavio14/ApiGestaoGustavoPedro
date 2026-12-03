using ApiGestaoProcessos.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiGestaoProcessos.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Autor> Autores { get; set; }

        public DbSet<Livro> Livros { get; set; }

        public DbSet<Leitor> Leitores { get; set; }

        public DbSet<Emprestimo> Emprestimos { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Um autor tem vários livros. Se o autor for apagado, o livro fica sem autor (SET NULL)
            modelBuilder.Entity<Livro>()
                .HasOne(l => l.Autor)
                .WithMany(a => a.Livros)
                .HasForeignKey(l => l.AutorId)
                .OnDelete(DeleteBehavior.SetNull);

            // Um empréstimo liga um leitor a um livro.
            // RESTRICT: o banco não deixa apagar leitor ou livro que tenha empréstimo
            modelBuilder.Entity<Emprestimo>(e =>
            {
                e.HasOne(x => x.Leitor)
                    .WithMany(x => x.Emprestimos)
                    .HasForeignKey(x => x.LeitorId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Livro)
                    .WithMany(x => x.Emprestimos)
                    .HasForeignKey(x => x.LivroId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

    }
}