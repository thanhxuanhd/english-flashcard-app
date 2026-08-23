using EnglishFlashcard.Domain.Entities;
using EnglishFlashcard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using EnglishFlashcard.Api.Interfaces;

namespace EnglishFlashcard.Api.Services;

public sealed class FlashcardNoteService(FlashcardDbContext db) : IFlashcardNoteService
{
    public async Task<IReadOnlyList<NoteResponse>> GetAsync(Guid userId, Guid flashcardId, CancellationToken cancellationToken) =>
        await db.FlashcardNotes.AsNoTracking().Where(x => x.UserId == userId && x.FlashcardId == flashcardId)
            .OrderByDescending(x => x.CreatedAt).Select(x => new NoteResponse(x.Id, x.FlashcardId, x.Text, x.CreatedAt, x.UpdatedAt)).ToListAsync(cancellationToken);

    public async Task<NoteResponse?> CreateAsync(Guid userId, Guid flashcardId, NoteRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Text) || !await db.Flashcards.AnyAsync(x => x.Id == flashcardId, cancellationToken))
        {
            return null;
        }
        FlashcardNote note = new() { Id = Guid.NewGuid(), UserId = userId, FlashcardId = flashcardId, Text = request.Text.Trim() };
        db.FlashcardNotes.Add(note); await db.SaveChangesAsync(cancellationToken);
        return new NoteResponse(note.Id, note.FlashcardId, note.Text, note.CreatedAt, note.UpdatedAt);
    }

    public async Task<bool> UpdateAsync(Guid userId, Guid flashcardId, Guid noteId, NoteRequest request, CancellationToken cancellationToken)
    {
        FlashcardNote? note = await db.FlashcardNotes.SingleOrDefaultAsync(x => x.Id == noteId && x.UserId == userId && x.FlashcardId == flashcardId, cancellationToken);
        if (note is null || string.IsNullOrWhiteSpace(request.Text))
        {
            return false;
        }

        note.Text = request.Text.Trim(); note.UpdatedAt = DateTime.UtcNow; await db.SaveChangesAsync(cancellationToken); return true;
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid flashcardId, Guid noteId, CancellationToken cancellationToken)
    {
        FlashcardNote? note = await db.FlashcardNotes.SingleOrDefaultAsync(x => x.Id == noteId && x.UserId == userId && x.FlashcardId == flashcardId, cancellationToken);
        if (note is null)
        {
            return false;
        }
        db.FlashcardNotes.Remove(note); await db.SaveChangesAsync(cancellationToken); return true;
    }
}
