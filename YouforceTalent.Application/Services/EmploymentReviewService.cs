using AutoMapper;
using YouforceTalent.Application.Dtos;
using YouforceTalent.Application.Interfaces.Services;
using YouforceTalent.Application.Utils;
using YouforceTalent.TenantData.Interfaces.UnitOfWorks;

namespace YouforceTalent.Application.Services;

public class EmploymentReviewService : IEmploymentReviewService
{
    private readonly IMapper _mapper;
    private readonly ITenantUnitOfWork _tenantUnitOfWork;

    public EmploymentReviewService(ITenantUnitOfWork tenantUnitOfWork, IMapper mapper)
    {
        _mapper = mapper;
        _tenantUnitOfWork = tenantUnitOfWork;
    }
    public async Task<Result<List<EmploymentReviewDto>>> GetAllEmploymentReview()
    {
        var employmentReviews = await _tenantUnitOfWork.EmploymentReviewRepository.GetAllEmploymentReview();

        var employmentReviewsDto = _mapper.Map<List<EmploymentReviewDto>>(employmentReviews);

        return Result.Success(employmentReviewsDto);
    }
}
