using AutoMapper;
using Domain.Entities;
using Service.DTOs.SliderInfo;
namespace Service.Helpers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<SliderInfoCreateDto, SliderInfo>();
            CreateMap<SliderInfo, SliderInfoDto>();
        }
    }
}
