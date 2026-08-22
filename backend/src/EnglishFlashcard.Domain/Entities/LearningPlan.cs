namespace EnglishFlashcard.Domain.Entities;

public class LearningPlan
{
    public Guid Id { get; set; }

    public Guid OwnerUserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime StartDate { get; set; } = DateTime.UtcNow;

    public DateTime? EndDate { get; set; }

    public int? TargetPace { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User? Owner { get; set; }

    public ICollection<LearningPlanItem> Items { get; set; } = new List<LearningPlanItem>();
}
