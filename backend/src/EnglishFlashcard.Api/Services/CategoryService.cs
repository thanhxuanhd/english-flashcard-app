using EnglishFlashcard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using EnglishFlashcard.Api.Interfaces;

namespace EnglishFlashcard.Api.Services;

public sealed class CategoryService(FlashcardDbContext db) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryResponse>> GetAsync(Guid userId, CancellationToken cancellationToken) =>
        await db.Categories.AsNoTracking().Where(x => x.OwnerUserId == userId)
            .OrderBy(x => x.Name).Select(x => new CategoryResponse(x.Id, x.Name, x.Description, x.CreatedAt))
            .ToListAsync(cancellationToken);

    public async Task<CategoryResponse?> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken) =>
        await db.Categories.AsNoTracking().Where(x => x.OwnerUserId == userId && x.Id == id)
            .Select(x => new CategoryResponse(x.Id, x.Name, x.Description, x.CreatedAt)).SingleOrDefaultAsync(cancellationToken);

    public async Task<CategoryResponse> CreateAsync(Guid userId, CategoryRequest request, CancellationToken cancellationToken)
    {
        Domain.Entities.Category category = new() { Id = Guid.NewGuid(), OwnerUserId = userId, Name = request.Name.Trim(), Description = request.Description?.Trim() };
        db.Categories.Add(category);
        await db.SaveChangesAsync(cancellationToken);
        return category.ToResponse();
    }

    public async Task<bool> UpdateAsync(Guid userId, Guid id, CategoryRequest request, CancellationToken cancellationToken)
    {
        Domain.Entities.Category? category = await db.Categories.SingleOrDefaultAsync(x => x.OwnerUserId == userId && x.Id == id, cancellationToken);
        if (category is null)
        {
            return false;
        }
        category.Name = request.Name.Trim();
        category.Description = request.Description?.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken)
    {
        Domain.Entities.Category? category = await db.Categories.SingleOrDefaultAsync(x => x.OwnerUserId == userId && x.Id == id, cancellationToken);
        if (category is null)
        {
            return false;
        }
        db.Categories.Remove(category);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
