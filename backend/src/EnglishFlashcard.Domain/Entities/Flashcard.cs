namespace EnglishFlashcard.Domain.Entities;

public class Flashcard
{
    public Guid Id { get; set; }

    public Guid CategoryId { get; set; }

    public string FrontText { get; set; } = string.Empty;

    public string? Pronunciation { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Category? Category { get; set; }

    public ICollection<FlashcardTranslation> Translations { get; set; } = new List<FlashcardTranslation>();

    public ICollection<LearningPlanItem> LearningPlanItems { get; set; } = new List<LearningPlanItem>();

    public ICollection<FlashcardNote> UserNotes { get; set; } = new List<FlashcardNote>();
}
