using EnglishFlashcard.Domain.Entities;

namespace EnglishFlashcard.Api.Services;

public sealed record RegisterRequest(string Email, string Password, string DisplayName);
public sealed record LoginRequest(string Email, string Password);
public sealed record AuthResponse(Guid UserId, string Email, string DisplayName, string Token);
public sealed record CategoryRequest(string Name, string? Description);
public sealed record CategoryResponse(Guid Id, string Name, string? Description, DateTime CreatedAt);
public sealed record TranslationRequest(string LanguageCode, string Text, bool IsPrimary);
public sealed record FlashcardRequest(string FrontText, string? Pronunciation, string? Notes, IReadOnlyList<TranslationRequest> Translations);
public sealed record TranslationResponse(string LanguageCode, string Text, bool IsPrimary);
public sealed record FlashcardResponse(Guid Id, Guid CategoryId, string FrontText, string? Pronunciation, string? Notes, IReadOnlyList<TranslationResponse> Translations);
public sealed record NoteRequest(string Text);
public sealed record NoteResponse(Guid Id, Guid FlashcardId, string Text, DateTime CreatedAt, DateTime UpdatedAt);
public sealed record LearningPlanRequest(string Name, DateTime StartDate, DateTime? EndDate, int? TargetPace);
public sealed record LearningPlanResponse(Guid Id, string Name, DateTime StartDate, DateTime? EndDate, int? TargetPace, DateTime CreatedAt);
public sealed record AddPlanItemRequest(Guid FlashcardId, Guid LearningPlanId);
public sealed record StudyResultRequest(bool Known);

internal static class CategoryMappings
{
    public static CategoryResponse ToResponse(this Category category) =>
        new(category.Id, category.Name, category.Description, category.CreatedAt);
}
