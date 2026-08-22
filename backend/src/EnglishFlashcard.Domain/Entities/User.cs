namespace EnglishFlashcard.Domain.Entities;

/// <summary>
/// Represents an authenticated application user and the resources they own.
/// </summary>
public class User
{
    /// <summary>
    /// Gets or sets the unique identifier for the user.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the user's email address used for authentication.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the securely hashed password.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the name displayed to other parts of the application.
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the UTC timestamp when the user was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets the categories owned by the user.
    /// </summary>
    public ICollection<Category> Categories { get; set; } = new List<Category>();

    /// <summary>
    /// Gets the learning plans owned by the user.
    /// </summary>
    public ICollection<LearningPlan> LearningPlans { get; set; } = new List<LearningPlan>();

    /// <summary>
    /// Gets the private flashcard notes authored by the user.
    /// </summary>
    public ICollection<FlashcardNote> FlashcardNotes { get; set; } = new List<FlashcardNote>();
}
