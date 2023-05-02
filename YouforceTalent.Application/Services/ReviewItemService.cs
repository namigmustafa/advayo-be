using AutoMapper;
using FluentValidation;
using YouforceTalent.Application.Dtos;
using YouforceTalent.Application.Extensions;
using YouforceTalent.Application.Interfaces.Services;
using YouforceTalent.Application.Utils;
using YouforceTalent.TenantData.Entities;
using YouforceTalent.TenantData.Interfaces.UnitOfWorks;

namespace YouforceTalent.Application.Services;

public class ReviewItemService : IReviewItemService
{
    private readonly IMapper _mapper;
    private readonly ITenantUnitOfWork _tenantUnitOfWork;
    private readonly IValidator<ReviewItemCreateDto> _reviewItemCreateValidator;

    public ReviewItemService(IMapper mapper, ITenantUnitOfWork tenantUnitOfWork, IValidator<ReviewItemCreateDto> reviewItemCreateValidator)
    {
        _mapper = mapper;
        _tenantUnitOfWork = tenantUnitOfWork;
        _reviewItemCreateValidator = reviewItemCreateValidator;
    }

    public async Task<Result> Create(ReviewItemCreateDto reviewItemDto)
    {
        var validationResult = await _reviewItemCreateValidator.ValidateAsync(reviewItemDto);
        if (!validationResult.IsValid)
        {
            return Result.Fail(Errors.General.ValidationError(nameof(ReviewItemCreateDto), validationResult.JoinErrorMessages()));
        }

        var question = _mapper.Map<ReviewItem>(reviewItemDto);

        await _tenantUnitOfWork.ReviewItemRepository.AddAsync(question);

        await _tenantUnitOfWork.CommitAsync();

        return Result.Success();
    }

    public async Task<Result<List<ReviewItemDto>>> GetAll()
    {
        var questions = await _tenantUnitOfWork.ReviewItemRepository.GetAll();

        var questionDto = _mapper.Map<List<ReviewItemDto>>(questions.ToList());

        return Result.Success(questionDto);
    }

    public async Task<Result<List<ReviewItemDto>>> GetAllReviewItemsByEmploymentId(int employmentId)
    {
        var allReviewsEmployment = await _tenantUnitOfWork.ReviewItemRepository.GetAllReviewItemsByEmploymentId(employmentId);

        if (allReviewsEmployment.Count() == 0)
            return Result.Fail<List<ReviewItemDto>>(Errors.General.NotFound(nameof(ReviewItem), employmentId));

        var allReviewsEmploymentDto = _mapper.Map<List<ReviewItemDto>>(allReviewsEmployment);

        return Result.Success(allReviewsEmploymentDto);
    }

    public async Task<Result<ReviewItemDto>> GetById(int id)
    {
        var reviewItems = await _tenantUnitOfWork.ReviewItemRepository.GetByIdAsync(id);

        if (reviewItems == null)
            return Result.Fail<ReviewItemDto>(Errors.General.NotFound(nameof(ReviewItem), id));

        var questionDto = _mapper.Map<ReviewItemDto>(reviewItems);

        return Result.Success(questionDto);
    }
}
