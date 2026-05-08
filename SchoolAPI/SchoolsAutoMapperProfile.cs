using AutoMapper;
using SchoolAPI.DTOs;
using SchoolAPI.Models;

namespace SchoolAPI
{
    public class SchoolsAutoMapperProfile : Profile
    {
        public SchoolsAutoMapperProfile()
        {
            // School → SchoolDto
            CreateMap<School, SchoolDto>();

            // SchoolDto → School
            CreateMap<SchoolDto, School>()
                .ForMember(dest => dest.Director, opt => opt.MapFrom(src => ""))
                .ForMember(dest => dest.WebSite, opt => opt.MapFrom(src => ""));
        }
    }
}