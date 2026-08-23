using EnglishFlashcard.Api.Services;

namespace EnglishFlashcard.Api.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryResponse>> GetAsync(Guid userId, CancellationToken cancellationToken);
    Task<CategoryResponse?> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken);
    Task<CategoryResponse> CreateAsync(Guid userId, CategoryRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Guid userId, Guid id, CategoryRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken);
}
