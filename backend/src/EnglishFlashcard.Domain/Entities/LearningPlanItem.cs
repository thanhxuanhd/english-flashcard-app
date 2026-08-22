namespace EnglishFlashcard.Domain.Entities;

public class LearningPlanItem
{
    public Guid Id { get; set; }

    public Guid LearningPlanId { get; set; }

    public Guid FlashcardId { get; set; }

    public LearningPlanItemStatus Status { get; set; } = LearningPlanItemStatus.NotStarted;

    public DateTime? LastReviewedAt { get; set; }

    public DateTime? NextReviewAt { get; set; }

    public LearningPlan? LearningPlan { get; set; }

    public Flashcard? Flashcard { get; set; }
}
