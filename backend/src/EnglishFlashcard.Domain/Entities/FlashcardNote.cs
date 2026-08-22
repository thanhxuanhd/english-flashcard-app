namespace EnglishFlashcard.Domain.Entities;

/// <summary>
/// Represents a private, per-user note attached to a flashcard. Distinct from
/// <see cref="Flashcard.Notes"/>, which is a single owner/author-level note.
/// A user may have multiple notes over time for the same flashcard.
/// </summary>
public class FlashcardNote
{
    public Guid Id { get; set; }

    public Guid FlashcardId { get; set; }

    public Guid UserId { get; set; }

    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Flashcard? Flashcard { get; set; }

    public User? User { get; set; }
}
