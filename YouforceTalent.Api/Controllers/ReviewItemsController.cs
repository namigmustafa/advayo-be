using Microsoft.AspNetCore.Mvc;
using YouforceTalent.Application.Dtos;
using YouforceTalent.Application.Interfaces.Services;

namespace YouforceTalent.API.Controllers;

public class ReviewItemsController : BaseController
{
    private readonly IReviewItemService _reviewItemService;

    public ReviewItemsController(IReviewItemService reviewItemService)
    {
        _reviewItemService = reviewItemService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(ReviewItemCreateDto reviewItemsCreate)
    {
        var result = await _reviewItemService.Create(reviewItemsCreate);

        return FromResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var questions = await _reviewItemService.GetAll();

        return FromResult(questions);
    }

    [HttpGet("id")]
    public async Task<IActionResult> GetById(int id)
    {
        var question = await _reviewItemService.GetById(id);

        return FromResult(question);
    }

    [HttpGet("review-items-by-employment")]
    public async Task<IActionResult> GetAllReviewItemsByEmploymentId(int employmentId)
    {
        var question = await _reviewItemService.GetAllReviewItemsByEmploymentId(employmentId);

        return FromResult(question);
    }
}
