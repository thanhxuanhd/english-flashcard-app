using EnglishFlashcard.Api.Services;

namespace EnglishFlashcard.Api.Interfaces;

public interface IStudyService
{
    Task<FlashcardResponse?> NextAsync(Guid userId, Guid? categoryId, CancellationToken cancellationToken);
    Task<bool> RecordResultAsync(Guid userId, Guid flashcardId, bool known, CancellationToken cancellationToken);
}
