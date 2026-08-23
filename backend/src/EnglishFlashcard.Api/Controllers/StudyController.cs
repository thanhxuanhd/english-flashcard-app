using System.Security.Claims;
using EnglishFlashcard.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EnglishFlashcard.Api.Interfaces;

namespace EnglishFlashcard.Api.Controllers;

[ApiController, Authorize]
[Route("api/study")]
public sealed class StudyController(IStudyService study) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("next")]
    public async Task<ActionResult<FlashcardResponse>> Next(Guid? categoryId, CancellationToken cancellationToken)
    {
        FlashcardResponse? card = await study.NextAsync(UserId, categoryId, cancellationToken);
        if (card is null)
        {
            return NotFound();
        }
        return Ok(card);
    }

    [HttpPost("{flashcardId:guid}/result")]
    public async Task<IActionResult> Result(Guid flashcardId, StudyResultRequest request, CancellationToken cancellationToken)
    {
        bool recorded = await study.RecordResultAsync(UserId, flashcardId, request.Known, cancellationToken);
        if (!recorded)
        {
            return NotFound();
        }
        return NoContent();
    }
}
