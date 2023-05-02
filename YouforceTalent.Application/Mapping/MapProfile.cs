using AutoMapper;
using YouforceTalent.Application.Dtos;
using YouforceTalent.TenantData.Entities;

namespace YouforceTalent.Application.Mapping;

public class MapProfile : Profile
{
    public MapProfile()
    {
        CreateMap<Employee, EmployeeDto>().ReverseMap();
        CreateMap<Employment, EmploymentDto>().ReverseMap();
        CreateMap<ReviewItem, ReviewItemDto>().ReverseMap();
        CreateMap<ReviewItemType, ReviewItemTypeDto>().ReverseMap();
        CreateMap<ReviewItemData, ReviewItemDataDto>().ReverseMap();
        CreateMap<EmploymentReview, EmploymentReviewDto>().ReverseMap();
        CreateMap<ReviewTemplate, ReviewTemplateDto>().ReverseMap();
        CreateMap<Term, TermDto>().ReverseMap();
        CreateMap<EmploymentReviewStatus, EmploymentReviewStatusDto>().ReverseMap();
        CreateMap<ReviewTemplateItem, ReviewTemplateItemDto>().ReverseMap();
        CreateMap<ReviewItemCreateDto, ReviewItem>();
    }
}
