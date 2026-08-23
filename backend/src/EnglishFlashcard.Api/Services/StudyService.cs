using EnglishFlashcard.Domain.Entities;
using EnglishFlashcard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using EnglishFlashcard.Api.Interfaces;

namespace EnglishFlashcard.Api.Services;

public sealed class StudyService(FlashcardDbContext db) : IStudyService
{
    public async Task<FlashcardResponse?> NextAsync(Guid userId, Guid? categoryId, CancellationToken cancellationToken)
    {
        IQueryable<LearningPlanItem> query = db.LearningPlanItems.Include(x => x.Flashcard)!.ThenInclude(x => x!.Translations)
            .Where(x => x.LearningPlan != null && x.Flashcard != null && x.LearningPlan.OwnerUserId == userId && (!categoryId.HasValue || x.Flashcard.CategoryId == categoryId));
        LearningPlanItem? item = await query.OrderBy(x => x.NextReviewAt ?? DateTime.MinValue).FirstOrDefaultAsync(cancellationToken);
        return item?.Flashcard is { } card
            ? new FlashcardResponse(card.Id, card.CategoryId, card.FrontText, card.Pronunciation, card.Notes, card.Translations.Select(x => new TranslationResponse(x.LanguageCode, x.Text, x.IsPrimary)).ToList())
            : null;
    }

    public async Task<bool> RecordResultAsync(Guid userId, Guid flashcardId, bool known, CancellationToken cancellationToken)
    {
        LearningPlanItem? item = await db.LearningPlanItems.Include(x => x.LearningPlan)
            .Where(x => x.FlashcardId == flashcardId && x.LearningPlan!.OwnerUserId == userId)
            .OrderBy(x => x.NextReviewAt ?? DateTime.MinValue).FirstOrDefaultAsync(cancellationToken);
        if (item is null)
        {
            return false;
        }
        item.LastReviewedAt = DateTime.UtcNow;
        item.NextReviewAt = DateTime.UtcNow.AddDays(known ? 1 : 0);
        item.Status = known ? LearningPlanItemStatus.Mastered : LearningPlanItemStatus.InProgress;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
