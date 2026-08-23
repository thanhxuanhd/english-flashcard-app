using EnglishFlashcard.Api.Services;

namespace EnglishFlashcard.Api.Interfaces;

public interface ILearningPlanService
{
    Task<IReadOnlyList<LearningPlanResponse>> GetAsync(Guid userId, CancellationToken cancellationToken);
    Task<LearningPlanResponse?> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken);
    Task<LearningPlanResponse> CreateAsync(Guid userId, LearningPlanRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Guid userId, Guid id, LearningPlanRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken);
    Task<bool> AddItemAsync(Guid userId, Guid planId, Guid flashcardId, CancellationToken cancellationToken);
}
