using EnglishFlashcard.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnglishFlashcard.Infrastructure.Persistence.Configurations;

public class LearningPlanItemConfiguration : IEntityTypeConfiguration<LearningPlanItem>
{
    public void Configure(EntityTypeBuilder<LearningPlanItem> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.LearningPlanId, x.FlashcardId }).IsUnique();

        builder.HasOne(x => x.LearningPlan)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.LearningPlanId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Flashcard)
            .WithMany(x => x.LearningPlanItems)
            .HasForeignKey(x => x.FlashcardId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
