 using ApiGestaoProcessos.Data;
using ApiGestaoProcessos.Dtos;
using ApiGestaoProcessos.Dtos.Responses;
using ApiGestaoProcessos.Entities;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace ApiGestaoProcessos.Services
{
    public class LeitorService(AppDbContext context, IMapper mapper)
    {
        private readonly AppDbContext _context = context;
        private readonly IMapper _mapper = mapper;

        public async Task<ICollection<LeitorResponseDto>> FindAll()
        {
            return await _context.Leitores
                .ProjectTo<LeitorResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<LeitorResponseDto?> FindById(int id)
        {
            return await _context.Leitores
                .ProjectTo<LeitorResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<(bool Sucesso, string? Erro, LeitorResponseDto? Resultado)> Create(LeitorDto data)
        {
            Normalizar(data);

            var erro = await VerificarRepetidos(data, 0);

            if (erro is not null)
            {
                return (false, erro, null);
            }

            var leitor = _mapper.Map<Leitor>(data);

            await _context.Leitores.AddAsync(leitor);
            await _context.SaveChangesAsync();

            return (true, null, _mapper.Map<LeitorResponseDto>(leitor));
        }

        public async Task<(bool Encontrado, string? Erro)> Update(int id, LeitorDto data)
        {
            var leitor = await _context.Leitores.FirstOrDefaultAsync(x => x.Id == id);

            if (leitor is null)
            {
                return (false, null);
            }

            Normalizar(data);

            var erro = await VerificarRepetidos(data, id);

            if (erro is not null)
            {
                return (true, erro);
            }

            _mapper.Map(data, leitor);
            await _context.SaveChangesAsync();

            return (true, null);
        }

        public async Task<(bool Encontrado, string? Erro)> Delete(int id)
        {
            var leitor = await _context.Leitores.FirstOrDefaultAsync(x => x.Id == id);

            if (leitor is null)
            {
                return (false, null);
            }

            var temEmprestimos = await _context.Emprestimos.AnyAsync(e => e.LeitorId == id);

            if (temEmprestimos)
            {
                return (true, "Este leitor possui empréstimos e não pode ser excluído");
            }

            _context.Leitores.Remove(leitor);
            await _context.SaveChangesAsync();

            return (true, null);
        }

        // Histórico de empréstimos de um leitor (null = leitor não existe)
        public async Task<ICollection<EmprestimoResponseDto>?> FindEmprestimos(int leitorId)
        {
            var leitorExiste = await _context.Leitores
                .AnyAsync(l => l.Id == leitorId);

            if (!leitorExiste)
            {
                return null;
            }

            return await _context.Emprestimos
                .Where(e => e.LeitorId == leitorId)
                .OrderByDescending(e => e.Id)
                .ProjectTo<EmprestimoResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        // Tira pontos e traços do CPF e do telefone e deixa o e-mail em minúsculas
        private static void Normalizar(LeitorDto data)
        {
            data.Nome = data.Nome.Trim();
            data.Cpf = SomenteNumeros(data.Cpf);
            data.Telefone = SomenteNumeros(data.Telefone);
            data.Email = data.Email.Trim().ToLower();
        }

        private async Task<string?> VerificarRepetidos(LeitorDto data, int idIgnorado)
        {
            if (await _context.Leitores.AnyAsync(l => l.Cpf == data.Cpf && l.Id != idIgnorado))
            {
                return "Já existe um leitor com este CPF";
            }

            if (await _context.Leitores.AnyAsync(l => l.Email == data.Email && l.Id != idIgnorado))
            {
                return "Já existe um leitor com este e-mail";
            }

            if (await _context.Leitores.AnyAsync(l => l.Telefone == data.Telefone && l.Id != idIgnorado))
            {
                return "Já existe um leitor com este telefone";
            }

            return null;
        }

        private static string SomenteNumeros(string valor)
        {
            return new string(valor.Where(char.IsDigit).ToArray());
        }
    }
}