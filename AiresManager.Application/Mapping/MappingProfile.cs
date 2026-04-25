using AiresManager.Application.DTOs;
using AiresManager.Domain.Entities;
using AutoMapper;

namespace AiresManager.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ── Cliente ───────────────────────────────────────────────
        CreateMap<Cliente, ClienteDto>()
            .ForMember(dest => dest.EquiposCount,
                opt => opt.MapFrom(src => src.Equipos == null ? 0 : src.Equipos.Count));
        CreateMap<CreateClienteDto, Cliente>();
        CreateMap<UpdateClienteDto, Cliente>();

        // ── Tecnico ───────────────────────────────────────────────
        CreateMap<Tecnico, TecnicoDto>()
            .ForMember(dest => dest.NombreCompleto,
                opt => opt.MapFrom(src => src.NombreCompleto))
            .ForMember(dest => dest.ServiciosCount,
                opt => opt.MapFrom(src => src.Servicios == null ? 0 : src.Servicios.Count));
        CreateMap<CreateTecnicoDto, Tecnico>();
        CreateMap<UpdateTecnicoDto, Tecnico>();

        // ── Equipo ────────────────────────────────────────────────
        CreateMap<Equipo, EquipoDto>()
            .ForMember(dest => dest.ClienteNombre,
                opt => opt.MapFrom(src => src.Cliente == null ? "" : src.Cliente.Nombre))
            .ForMember(dest => dest.ServiciosCount,
                opt => opt.MapFrom(src => src.Servicios == null ? 0 : src.Servicios.Count));
        CreateMap<CreateEquipoDto, Equipo>();
        CreateMap<UpdateEquipoDto, Equipo>();

        // ── Servicio ──────────────────────────────────────────────
        CreateMap<Servicio, ServicioDto>()
            .ForMember(dest => dest.EquipoDesc,
                opt => opt.MapFrom(src => src.Equipo == null ? "" : $"{src.Equipo.Marca} {src.Equipo.Modelo}"))
            .ForMember(dest => dest.ClienteNombre,
                opt => opt.MapFrom(src => src.Equipo == null || src.Equipo.Cliente == null
                    ? "" : src.Equipo.Cliente.Nombre))
            .ForMember(dest => dest.TecnicoNombre,
                opt => opt.MapFrom(src => src.Tecnico == null ? "" : src.Tecnico.NombreCompleto));
        CreateMap<CreateServicioDto, Servicio>();
        CreateMap<UpdateServicioDto, Servicio>();
    }
}
