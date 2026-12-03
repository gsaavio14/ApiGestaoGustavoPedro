using ApiGestaoProcessos.Data;
using ApiGestaoProcessos.Dtos;
using ApiGestaoProcessos.Dtos.Responses;
using ApiGestaoProcessos.Entities;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace ApiGestaoProcessos.Services
{
    public class LivroService(AppDbContext context, IMapper mapper)
    {
        private readonly AppDbContext _context = context;
        private readonly IMapper _mapper = mapper;

        public async Task<ICollection<LivroResponseDto>> FindAll()
        {
            return await _context.Livros
                .ProjectTo<LivroResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<LivroResponseDto?> FindById(int id)
        {
            return await _context.Livros
                .ProjectTo<LivroResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<(bool Sucesso, string? Erro, LivroResponseDto? Resultado)> Create(LivroDto data)
        {
            data.Isbn = SomenteNumeros(data.Isbn);

            var erro = await Validar(data, 0);

            if (erro is not null)
            {
                return (false, erro, null);
            }

            var livro = _mapper.Map<Livro>(data);

            // Livro novo: todos os exemplares estão disponíveis
            livro.QuantidadeDisponivel = livro.QuantidadeTotal;

            await _context.Livros.AddAsync(livro);
            await _context.SaveChangesAsync();

            return (true, null, await FindById(livro.Id));
        }

        public async Task<(bool Encontrado, string? Erro)> Update(int id, LivroDto data)
        {
            var livro = await _context.Livros.FirstOrDefaultAsync(x => x.Id == id);

            if (livro is null)
            {
                return (false, null);
            }

            data.Isbn = SomenteNumeros(data.Isbn);

            var erro = await Validar(data, id);

            if (erro is not null)
            {
                return (true, erro);
            }

            var emprestados = livro.QuantidadeTotal - livro.QuantidadeDisponivel;

            if (data.QuantidadeTotal < emprestados)
            {
                return (true, $"A quantidade total não pode ser menor que a quantidade já emprestada ({emprestados})");
            }

            var diferenca = data.QuantidadeTotal - livro.QuantidadeTotal;

            _mapper.Map(data, livro);

            livro.QuantidadeDisponivel = Math.Max(0, livro.QuantidadeDisponivel + diferenca);

            await _context.SaveChangesAsync();

            return (true, null);
        }

        public async Task<(bool Encontrado, string? Erro)> Delete(int id)
        {
            var livro = await _context.Livros.FirstOrDefaultAsync(x => x.Id == id);

            if (livro is null)
            {
                return (false, null);
            }

            var temEmprestimos = await _context.Emprestimos.AnyAsync(e => e.LivroId == id);

            if (temEmprestimos)
            {
                return (true, "Este livro possui empréstimos e não pode ser excluído");
            }

            _context.Livros.Remove(livro);
            await _context.SaveChangesAsync();

            return (true, null);
        }

        // Regras que valem para criar e para atualizar. Devolve a mensagem de erro, ou null se estiver tudo certo
        private async Task<string?> Validar(LivroDto data, int idIgnorado)
        {
            var autorExiste = await _context.Autores.AnyAsync(a => a.Id == data.AutorId);

            if (!autorExiste)
            {
                return "Autor não encontrado";
            }

            var isbnRepetido = await _context.Livros
                .AnyAsync(l => l.Isbn == data.Isbn && l.Id != idIgnorado);

            if (isbnRepetido)
            {
                return "Já existe um livro com este ISBN";
            }

            if (data.Isbn.Length is < 10 or > 13)
            {
                return "O ISBN deve ter entre 10 e 13 números";
            }

            if (data.Era == "DC" && data.AnoPublicacao > DateTime.Now.Year)
            {
                return "O ano de publicação não pode ser no futuro";
            }

            return null;
        }

        private static string SomenteNumeros(string valor)
        {
            return new string(valor.Where(char.IsDigit).ToArray());
        }
    }
}