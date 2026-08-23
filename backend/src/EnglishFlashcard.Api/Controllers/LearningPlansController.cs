using System.Security.Claims;
using EnglishFlashcard.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EnglishFlashcard.Api.Interfaces;

namespace EnglishFlashcard.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/learning-plans")]
public sealed class LearningPlansController(ILearningPlanService plans) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public Task<IReadOnlyList<LearningPlanResponse>> Get(CancellationToken cancellationToken) => plans.GetAsync(UserId, cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LearningPlanResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        LearningPlanResponse? result = await plans.GetAsync(UserId, id, cancellationToken);
        if (result is null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<LearningPlanResponse>> Create(LearningPlanRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest();
        }
        LearningPlanResponse result = await plans.CreateAsync(UserId, request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, LearningPlanRequest request, CancellationToken cancellationToken)
    {
        bool updated = await plans.UpdateAsync(UserId, id, request, cancellationToken);
        if (!updated)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        bool deleted = await plans.DeleteAsync(UserId, id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpPost("{id:guid}/items")]
    public async Task<IActionResult> AddItem(Guid id, AddPlanItemRequest request, CancellationToken cancellationToken)
    {
        bool added = await plans.AddItemAsync(UserId, id, request.FlashcardId, cancellationToken);
        if (!added)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpPost("/api/flashcards/{flashcardId:guid}/add-to-plan")]
    public async Task<IActionResult> QuickAdd(Guid flashcardId, AddPlanItemRequest request, CancellationToken cancellationToken)
    {
        bool added = await plans.AddItemAsync(UserId, request.LearningPlanId, flashcardId, cancellationToken);
        if (!added)
        {
            return NotFound();
        }
        return NoContent();
    }
}
