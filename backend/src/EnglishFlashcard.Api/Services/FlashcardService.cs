using EnglishFlashcard.Domain.Entities;
using EnglishFlashcard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using EnglishFlashcard.Api.Interfaces;

namespace EnglishFlashcard.Api.Services;

public sealed class FlashcardService(FlashcardDbContext db) : IFlashcardService
{
    public async Task<IReadOnlyList<FlashcardResponse>> GetByCategoryAsync(Guid userId, Guid categoryId, CancellationToken cancellationToken) =>
        (await db.Flashcards.AsNoTracking().Where(x => x.CategoryId == categoryId && x.Category!.OwnerUserId == userId)
            .Include(x => x.Translations).ToListAsync(cancellationToken)).Select(ToResponse).ToList();

    public async Task<FlashcardResponse?> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken) =>
        (await db.Flashcards.AsNoTracking().Where(x => x.Id == id && x.Category!.OwnerUserId == userId)
            .Include(x => x.Translations).SingleOrDefaultAsync(cancellationToken)) is { } card ? ToResponse(card) : null;

    public async Task<FlashcardResponse?> CreateAsync(Guid userId, Guid categoryId, FlashcardRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Categories.AnyAsync(x => x.Id == categoryId && x.OwnerUserId == userId, cancellationToken) || !Valid(request))
        {
            return null;
        }
        Flashcard card = new() { Id = Guid.NewGuid(), CategoryId = categoryId, FrontText = request.FrontText.Trim(), Pronunciation = request.Pronunciation?.Trim(), Notes = request.Notes?.Trim() };
        card.Translations = request.Translations.Select(x => new FlashcardTranslation { Id = Guid.NewGuid(), FlashcardId = card.Id, LanguageCode = x.LanguageCode.Trim().ToLowerInvariant(), Text = x.Text.Trim(), IsPrimary = x.IsPrimary }).ToList();
        db.Flashcards.Add(card);
        await db.SaveChangesAsync(cancellationToken);
        return new FlashcardResponse(card.Id, card.CategoryId, card.FrontText, card.Pronunciation, card.Notes, card.Translations.Select(x => new TranslationResponse(x.LanguageCode, x.Text, x.IsPrimary)).ToList());
    }

    public async Task<bool> UpdateAsync(Guid userId, Guid id, FlashcardRequest request, CancellationToken cancellationToken)
    {
        if (!Valid(request))
        {
            return false;
        }
        Flashcard? card = await db.Flashcards.Include(x => x.Translations).Where(x => x.Id == id && x.Category!.OwnerUserId == userId).SingleOrDefaultAsync(cancellationToken);
        if (card is null)
        {
            return false;
        }
        card.FrontText = request.FrontText.Trim(); card.Pronunciation = request.Pronunciation?.Trim(); card.Notes = request.Notes?.Trim();
        db.FlashcardTranslations.RemoveRange(card.Translations);
        card.Translations = request.Translations.Select(x => new FlashcardTranslation { Id = Guid.NewGuid(), FlashcardId = id, LanguageCode = x.LanguageCode.Trim().ToLowerInvariant(), Text = x.Text.Trim(), IsPrimary = x.IsPrimary }).ToList();
        card.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken)
    {
        Flashcard? card = await db.Flashcards.Where(x => x.Id == id && x.Category!.OwnerUserId == userId).SingleOrDefaultAsync(cancellationToken);
        if (card is null)
        {
            return false;
        }
        db.Flashcards.Remove(card); await db.SaveChangesAsync(cancellationToken); return true;
    }

    private static bool Valid(FlashcardRequest request) =>
        !string.IsNullOrWhiteSpace(request.FrontText) && request.Translations.Count > 0 &&
        request.Translations.All(x => !string.IsNullOrWhiteSpace(x.LanguageCode) && !string.IsNullOrWhiteSpace(x.Text)) &&
        request.Translations.Select(x => x.LanguageCode.Trim().ToLowerInvariant()).Distinct().Count() == request.Translations.Count;

    private static FlashcardResponse ToResponse(Flashcard x) =>
        new(x.Id, x.CategoryId, x.FrontText, x.Pronunciation, x.Notes, x.Translations.OrderByDescending(t => t.IsPrimary).Select(t => new TranslationResponse(t.LanguageCode, t.Text, t.IsPrimary)).ToList());
}
