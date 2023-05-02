using YouforceTalent.Application.Dtos;
using YouforceTalent.Application.Utils;

namespace YouforceTalent.Application.Interfaces.Services;

public interface IEmploymentReviewService
{
    Task<Result<List<EmploymentReviewDto>>> GetAllEmploymentReview();
}
