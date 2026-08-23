using EnglishFlashcard.Domain.Entities;
using EnglishFlashcard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using EnglishFlashcard.Api.Interfaces;

namespace EnglishFlashcard.Api.Services;

public sealed class LearningPlanService(FlashcardDbContext db) : ILearningPlanService
{
    public async Task<IReadOnlyList<LearningPlanResponse>> GetAsync(Guid userId, CancellationToken cancellationToken) =>
        (await db.LearningPlans.AsNoTracking().Where(x => x.OwnerUserId == userId)
            .OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken)).Select(ToResponse).ToList();

    public async Task<LearningPlanResponse?> GetAsync(Guid userId, Guid id, CancellationToken cancellationToken) =>
        (await db.LearningPlans.AsNoTracking().Where(x => x.OwnerUserId == userId && x.Id == id).SingleOrDefaultAsync(cancellationToken)) is { } plan ? ToResponse(plan) : null;

    public async Task<LearningPlanResponse> CreateAsync(Guid userId, LearningPlanRequest request, CancellationToken cancellationToken)
    {
        LearningPlan plan = new() { Id = Guid.NewGuid(), OwnerUserId = userId, Name = request.Name.Trim(), StartDate = request.StartDate, EndDate = request.EndDate, TargetPace = request.TargetPace };
        db.LearningPlans.Add(plan); await db.SaveChangesAsync(cancellationToken); return new LearningPlanResponse(plan.Id, plan.Name, plan.StartDate, plan.EndDate, plan.TargetPace, plan.CreatedAt);
    }

    public async Task<bool> UpdateAsync(Guid userId, Guid id, LearningPlanRequest request, CancellationToken cancellationToken)
    {
        LearningPlan? plan = await db.LearningPlans.SingleOrDefaultAsync(x => x.OwnerUserId == userId && x.Id == id, cancellationToken);
        if (plan is null || string.IsNullOrWhiteSpace(request.Name))
        {
            return false;
        }
        plan.Name = request.Name.Trim(); plan.StartDate = request.StartDate; plan.EndDate = request.EndDate; plan.TargetPace = request.TargetPace;
        await db.SaveChangesAsync(cancellationToken); return true;
    }

    public async Task<bool> DeleteAsync(Guid userId, Guid id, CancellationToken cancellationToken)
    {
        LearningPlan? plan = await db.LearningPlans.SingleOrDefaultAsync(x => x.OwnerUserId == userId && x.Id == id, cancellationToken);
        if (plan is null)
        {
            return false;
        }
        db.LearningPlans.Remove(plan); await db.SaveChangesAsync(cancellationToken); return true;
    }

    public async Task<bool> AddItemAsync(Guid userId, Guid planId, Guid flashcardId, CancellationToken cancellationToken)
    {
        bool planOwned = await db.LearningPlans.AnyAsync(x => x.Id == planId && x.OwnerUserId == userId, cancellationToken);
        bool flashcardOwned = await db.Flashcards.AnyAsync(x => x.Id == flashcardId && x.Category!.OwnerUserId == userId, cancellationToken);
        if (!planOwned || !flashcardOwned)
        {
            return false;
        }
        bool alreadyAssigned = await db.LearningPlanItems.AnyAsync(x => x.LearningPlanId == planId && x.FlashcardId == flashcardId, cancellationToken);
        if (alreadyAssigned)
        {
            return true;
        }
        db.LearningPlanItems.Add(new LearningPlanItem { Id = Guid.NewGuid(), LearningPlanId = planId, FlashcardId = flashcardId });
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static LearningPlanResponse ToResponse(LearningPlan x) => new(x.Id, x.Name, x.StartDate, x.EndDate, x.TargetPace, x.CreatedAt);
}
