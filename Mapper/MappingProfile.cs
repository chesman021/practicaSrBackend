using AutoMapper;
using practicaSr.Dtos;
using practicaSr.Models;

namespace practicaSr.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Participante, ParticipanteDto>().ReverseMap();
        }
    }
}
