using Microsoft.AspNetCore.Mvc;
using YouforceTalent.Application.Interfaces.Services;

namespace YouforceTalent.API.Controllers;

public class EmploymentReviewsController : BaseController
{
	private readonly IEmploymentReviewService _employmentReviewService;
	public EmploymentReviewsController(IEmploymentReviewService employmentReviewService)
	{
		_employmentReviewService = employmentReviewService;
	}

    [HttpGet("employment-reviews")]
    public async Task<IActionResult> GetAllEmploymentReview()
	{
        var employmentReviews = await _employmentReviewService.GetAllEmploymentReview();

		return FromResult(employmentReviews);

    }
}
