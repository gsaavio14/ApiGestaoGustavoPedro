using ApiGestaoProcessos.Data;
using ApiGestaoProcessos.Dtos;
using ApiGestaoProcessos.Dtos.Responses;
using ApiGestaoProcessos.Entities;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace ApiGestaoProcessos.Services
{
    public class AutorService(AppDbContext context, IMapper mapper)
    {
        private readonly AppDbContext _context = context;
        private readonly IMapper _mapper = mapper;

        public async Task<ICollection<AutorResponseDto>> FindAll()
        {
            return await _context.Autores
                .ProjectTo<AutorResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }

        public async Task<AutorResponseDto?> FindById(int id)
        {
            return await _context.Autores
                .ProjectTo<AutorResponseDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<AutorResponseDto> Create(AutorDto data)
        {
            var autor = _mapper.Map<Autor>(data);

            await _context.Autores.AddAsync(autor);
            await _context.SaveChangesAsync();

            return _mapper.Map<AutorResponseDto>(autor);
        }

        public async Task<bool> Update(int id, AutorDto data)
        {
            var autor = await _context.Autores.FirstOrDefaultAsync(x => x.Id == id);

            if (autor is null)
            {
                return false;
            }

            _mapper.Map(data, autor);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> Delete(int id)
        {
            var autor = await _context.Autores.FirstOrDefaultAsync(x => x.Id == id);

            if (autor is null)
            {
                return false;
            }

            _context.Autores.Remove(autor);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<ICollection<LivroResponseDto>?> FindLivros(int autorId)
        {
            var autorExiste = await _context.Autores
                .AnyAsync(a => a.Id == autorId);

            if (!autorExiste)
            {
                return null;
            }

            return await _context.Livros
                .Where(l => l.AutorId == autorId)
                .ProjectTo<LivroResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();
        }
    }
}