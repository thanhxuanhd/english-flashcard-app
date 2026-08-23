using EnglishFlashcard.Api.Services;

namespace EnglishFlashcard.Api.Interfaces;

public interface IFlashcardService
{
    Task<IReadOnlyList<FlashcardResponse>> GetByCategoryAsync(Guid userId, Guid categoryId, CancellationToken cancellationToken);
    Task<FlashcardResponse?> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken);
    Task<FlashcardResponse?> CreateAsync(Guid userId, Guid categoryId, FlashcardRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Guid userId, Guid id, FlashcardRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken);
}
