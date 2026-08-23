using System.Security.Claims;
using EnglishFlashcard.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EnglishFlashcard.Api.Interfaces;

namespace EnglishFlashcard.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/flashcards/{flashcardId:guid}/notes")]
public sealed class FlashcardNotesController(IFlashcardNoteService notes) : ControllerBase
{
    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public Task<IReadOnlyList<NoteResponse>> Get(Guid flashcardId, CancellationToken cancellationToken) => notes.GetAsync(UserId, flashcardId, cancellationToken);

    [HttpPost]
    public async Task<ActionResult<NoteResponse>> Create(Guid flashcardId, NoteRequest request, CancellationToken cancellationToken)
    {
        NoteResponse? result = await notes.CreateAsync(UserId, flashcardId, request, cancellationToken);
        if (result is null)
        {
            return BadRequest();
        }
        return Ok(result);
    }

    [HttpPut("{noteId:guid}")]
    public async Task<IActionResult> Update(Guid flashcardId, Guid noteId, NoteRequest request, CancellationToken cancellationToken)
    {
        bool updated = await notes.UpdateAsync(UserId, flashcardId, noteId, request, cancellationToken);
        if (!updated)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpDelete("{noteId:guid}")]
    public async Task<IActionResult> Delete(Guid flashcardId, Guid noteId, CancellationToken cancellationToken)
    {
        bool deleted = await notes.DeleteAsync(UserId, flashcardId, noteId, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}
