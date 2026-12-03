using ApiGestaoProcessos.Dtos;
using ApiGestaoProcessos.Dtos.Responses;
using ApiGestaoProcessos.Entities;
using AutoMapper;

namespace ApiGestaoProcessos.Profiles
{
    public class AppProfile : Profile
    {
        public AppProfile()
        {
            CreateMap<AutorDto, Autor>();

            CreateMap<Autor, AutorResponseDto>();

            // Ano a.C. é guardado como número negativo.
            // A quantidade disponível NÃO vem do DTO: quem controla é o service.
            CreateMap<LivroDto, Livro>()
                .ForMember(
                    dest => dest.AnoPublicacao,
                    opt => opt.MapFrom(src => src.Era == "AC" ? -src.AnoPublicacao : src.AnoPublicacao)
                )
                .ForMember(
                    dest => dest.QuantidadeDisponivel,
                    opt => opt.Ignore()
                );

            CreateMap<Livro, LivroResponseDto>()
                .ForMember(
                    dest => dest.AnoPublicacao,
                    opt => opt.MapFrom(src => src.AnoPublicacao < 0 ? -src.AnoPublicacao : src.AnoPublicacao)
                )
                .ForMember(
                    dest => dest.Era,
                    opt => opt.MapFrom(src => src.AnoPublicacao < 0 ? "AC" : "DC")
                )
                .ForMember(
                    dest => dest.Disponibilidade,
                    opt => opt.MapFrom(src => src.QuantidadeDisponivel > 0 ? "Disponível" : "Indisponível")
                );

            CreateMap<LeitorDto, Leitor>();

            CreateMap<Leitor, LeitorResponseDto>();

            CreateMap<Emprestimo, EmprestimoResponseDto>()
                .ForMember(
                    dest => dest.Situacao,
                    opt => opt.MapFrom(src =>
                        src.DataEfetivaDevolucao != null
                            ? "Devolvido"
                            : (src.DataPrevistaDevolucao < DateTime.Now ? "Atrasado" : "Em andamento"))
                );
        }
    }
}