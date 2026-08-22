using EnglishFlashcard.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnglishFlashcard.Infrastructure.Persistence.Configurations;

public class FlashcardTranslationConfiguration : IEntityTypeConfiguration<FlashcardTranslation>
{
    public void Configure(EntityTypeBuilder<FlashcardTranslation> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.LanguageCode).HasMaxLength(10).IsRequired();
        builder.Property(x => x.Text).HasMaxLength(2000).IsRequired();
        builder.HasIndex(x => new { x.FlashcardId, x.LanguageCode }).IsUnique();

        builder.HasOne(x => x.Flashcard)
            .WithMany(x => x.Translations)
            .HasForeignKey(x => x.FlashcardId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
