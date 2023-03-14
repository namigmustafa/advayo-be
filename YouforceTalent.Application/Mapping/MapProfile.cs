using AutoMapper;
using YouforceTalent.Application.Dtos;
using YouforceTalent.Data.Entities;

namespace YouforceTalent.Application.Mapping;

public class MapProfile : Profile
{
    public MapProfile()
    {
        CreateMap<Employee, EmployeeDto>().ReverseMap();
    }
}
