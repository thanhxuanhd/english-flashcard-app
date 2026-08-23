using EnglishFlashcard.Api.Services;

namespace EnglishFlashcard.Api.Interfaces;

public interface IFlashcardNoteService
{
    Task<IReadOnlyList<NoteResponse>> GetAsync(Guid userId, Guid flashcardId, CancellationToken cancellationToken);
    Task<NoteResponse?> CreateAsync(Guid userId, Guid flashcardId, NoteRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Guid userId, Guid flashcardId, Guid noteId, NoteRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid userId, Guid flashcardId, Guid noteId, CancellationToken cancellationToken);
}
