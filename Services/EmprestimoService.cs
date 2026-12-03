using ApiGestaoProcessos.Data;
using ApiGestaoProcessos.Dtos;
using ApiGestaoProcessos.Dtos.Responses;
using ApiGestaoProcessos.Entities;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace ApiGestaoProcessos.Services
{
    public class EmprestimoService(AppDbContext context, IMapper mapper)
    {
        private const int DiasDeEmprestimo = 14;
        private const decimal ValorMultaPorDia = 1m;
        private const int LimiteEmprestimosAbertos = 3;

        private readonly AppDbContext _context = context;
        private readonly IMapper _mapper = mapper;

        public async Task<ICollection<EmprestimoResponseDto>> FindAll()
        {
            return await _context.Emprestimos
                .OrderByDescending(e => e.Id)
                .ProjectTo<EmprestimoResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<EmprestimoResponseDto?> FindById(int id)
        {
            return await _context.Emprestimos
                .ProjectTo<EmprestimoResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<(bool Sucesso, string? Erro, EmprestimoResponseDto? Resultado)> Create(EmprestimoDto data)
        {
            var leitorExiste = await _context.Leitores.AnyAsync(l => l.Id == data.LeitorId);

            if (!leitorExiste)
            {
                return (false, "Leitor não encontrado", null);
            }

            var livro = await _context.Livros.FirstOrDefaultAsync(l => l.Id == data.LivroId);

            if (livro is null)
            {
                return (false, "Livro não encontrado", null);
            }

            if (livro.QuantidadeDisponivel <= 0)
            {
                return (false, "Não há exemplares disponíveis deste livro", null);
            }

            // Livros que o leitor ainda não devolveu
            var livrosEmAberto = await _context.Emprestimos
                .Where(e => e.LeitorId == data.LeitorId && e.DataEfetivaDevolucao == null)
                .Select(e => e.LivroId)
                .ToListAsync();

            if (livrosEmAberto.Contains(data.LivroId))
            {
                return (false, "Este leitor já está com um exemplar deste livro", null);
            }

            if (livrosEmAberto.Count >= LimiteEmprestimosAbertos)
            {
                return (false, $"Este leitor já atingiu o limite de {LimiteEmprestimosAbertos} livros emprestados", null);
            }

            var hoje = DateTime.Now;

            var emprestimo = new Emprestimo
            {
                LeitorId = data.LeitorId,
                LivroId = data.LivroId,
                DataEmprestimo = hoje,
                DataPrevistaDevolucao = hoje.AddDays(DiasDeEmprestimo)
            };

            // Saiu um exemplar da estante
            livro.QuantidadeDisponivel -= 1;

            await _context.Emprestimos.AddAsync(emprestimo);
            await _context.SaveChangesAsync();

            return (true, null, await FindById(emprestimo.Id));
        }

        // Renovação: muda a data prevista de devolução
        public async Task<(bool Encontrado, string? Erro)> Update(int id, EmprestimoUpdateDto data)
        {
            var emprestimo = await _context.Emprestimos.FirstOrDefaultAsync(x => x.Id == id);

            if (emprestimo is null)
            {
                return (false, null);
            }

            if (emprestimo.DataEfetivaDevolucao is not null)
            {
                return (true, "Este empréstimo já foi devolvido e não pode ser alterado");
            }

            var novaData = data.DataPrevistaDevolucao.ToDateTime(new TimeOnly(23, 59));

            if (novaData < emprestimo.DataEmprestimo.Date)
            {
                return (true, "A data prevista não pode ser anterior à data do empréstimo");
            }

            emprestimo.DataPrevistaDevolucao = novaData;
            await _context.SaveChangesAsync();

            return (true, null);
        }

        public async Task<(bool Encontrado, string? Erro, EmprestimoResponseDto? Resultado)> Devolver(int id)
        {
            var emprestimo = await _context.Emprestimos
                .Include(e => e.Livro)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (emprestimo is null)
            {
                return (false, null, null);
            }

            if (emprestimo.DataEfetivaDevolucao is not null)
            {
                return (true, "Este livro já foi devolvido", null);
            }

            var agora = DateTime.Now;
            var multa = 0m;

            // Multa de R$ 1,00 por dia de atraso (dia começado conta como dia inteiro)
            if (agora > emprestimo.DataPrevistaDevolucao)
            {
                var diasDeAtraso = (int)Math.Ceiling((agora - emprestimo.DataPrevistaDevolucao).TotalDays);
                multa = diasDeAtraso * ValorMultaPorDia;
            }

            // O exemplar voltou pra estante
            emprestimo.Livro.QuantidadeDisponivel += 1;

            emprestimo.DataEfetivaDevolucao = agora;
            emprestimo.ValorMulta = multa;

            await _context.SaveChangesAsync();

            return (true, null, await FindById(id));
        }

        public async Task<bool> Delete(int id)
        {
            var emprestimo = await _context.Emprestimos
                .Include(e => e.Livro)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (emprestimo is null)
            {
                return false;
            }

            // Se ainda não tinha sido devolvido, o exemplar volta pra estante
            if (emprestimo.DataEfetivaDevolucao is null)
            {
                emprestimo.Livro.QuantidadeDisponivel += 1;
            }

            _context.Emprestimos.Remove(emprestimo);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}