using EnglishFlashcard.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnglishFlashcard.Infrastructure.Persistence;

public class FlashcardDbContext(DbContextOptions<FlashcardDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Flashcard> Flashcards => Set<Flashcard>();

    public DbSet<FlashcardTranslation> FlashcardTranslations => Set<FlashcardTranslation>();

    public DbSet<FlashcardNote> FlashcardNotes => Set<FlashcardNote>();

    public DbSet<LearningPlan> LearningPlans => Set<LearningPlan>();

    public DbSet<LearningPlanItem> LearningPlanItems => Set<LearningPlanItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FlashcardDbContext).Assembly);
    }
}
