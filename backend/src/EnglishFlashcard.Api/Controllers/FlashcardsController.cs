using System.Security.Claims;
using EnglishFlashcard.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EnglishFlashcard.Api.Interfaces;

namespace EnglishFlashcard.Api.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public sealed class FlashcardsController(IFlashcardService flashcards) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("categories/{categoryId:guid}/flashcards")]
    public Task<IReadOnlyList<FlashcardResponse>> GetByCategory(Guid categoryId, CancellationToken cancellationToken) => flashcards.GetByCategoryAsync(UserId, categoryId, cancellationToken);

    [HttpGet("flashcards/{id:guid}")]
    public async Task<ActionResult<FlashcardResponse>> Get(Guid id, CancellationToken cancellationToken)
    {
        FlashcardResponse? result = await flashcards.GetAsync(UserId, id, cancellationToken);
        if (result is null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpPost("categories/{categoryId:guid}/flashcards")]
    public async Task<ActionResult<FlashcardResponse>> Create(Guid categoryId, FlashcardRequest request, CancellationToken cancellationToken)
    {
        FlashcardResponse? result = await flashcards.CreateAsync(UserId, categoryId, request, cancellationToken);
        if (result is null)
        {
            return BadRequest("Invalid request or category.");
        }
        return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
    }

    [HttpPut("flashcards/{id:guid}")]
    public async Task<IActionResult> Update(Guid id, FlashcardRequest request, CancellationToken cancellationToken)
    {
        bool updated = await flashcards.UpdateAsync(UserId, id, request, cancellationToken);
        if (!updated)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("flashcards/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        bool deleted = await flashcards.DeleteAsync(UserId, id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}
