namespace EnglishFlashcard.Domain.Entities;

public class Category
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public Guid OwnerUserId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? Owner { get; set; }

    public ICollection<Flashcard> Flashcards { get; set; } = new List<Flashcard>();
}
