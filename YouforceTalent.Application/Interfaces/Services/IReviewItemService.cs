using YouforceTalent.Application.Dtos;
using YouforceTalent.Application.Utils;

namespace YouforceTalent.Application.Interfaces.Services;

public interface IReviewItemService
{
    Task<Result> Create(ReviewItemCreateDto reviewItemCreateDto);
    Task<Result<List<ReviewItemDto>>> GetAll();
    Task<Result<ReviewItemDto>> GetById(int id);
    Task<Result<List<ReviewItemDto>>> GetAllReviewItemsByEmploymentId(int employmentId);
}
