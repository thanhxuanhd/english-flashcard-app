namespace EnglishFlashcard.Domain.Entities;

public class FlashcardTranslation
{
    public Guid Id { get; set; }

    public Guid FlashcardId { get; set; }

    public string LanguageCode { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public bool IsPrimary { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Flashcard? Flashcard { get; set; }
}
