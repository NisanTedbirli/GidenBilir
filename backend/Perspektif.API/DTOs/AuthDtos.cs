namespace Perspektif.API.DTOs;

public record RegisterRequest(
    string FullName,
    string Email,
    string Password,
    int NationalityId);

public record LoginRequest(
    string Email,
    string Password);

public record AuthResponse(
    string Token,
    int UserId,
    string FullName,
    string Email,
    string NationalityCode,
    string NationalityFlag);

public record ExperienceCreateRequest(
    string Title,
    string Description,
    int Rating,
    int? CountryId,
    int? CategoryId,
    DateTime? VisitDate,
    string? City,
    string? BudgetLevel);

public record ExperienceDto(
    int Id,
    string Title,
    string Description,
    int Rating,
    DateTime? VisitDate,
    DateTime CreatedAt,
    string CountryName,
    string CountryFlag,
    string CategoryName,
    string CategoryIcon,
    int AuthorId,
    string AuthorName,
    string AuthorNationality,
    string AuthorNationalityFlag,
    List<string> PhotoUrls,
    string? City,
    string? BudgetLevel,
    int LikeCount,
    bool IsLikedByMe);

public record CommentDto(
    int Id,
    string Text,
    DateTime CreatedAt,
    int AuthorId,
    string AuthorName,
    string AuthorNationalityFlag);

public record AddCommentRequest(string Text);

public record ExperienceUpdateRequest(
    string Title,
    string Description,
    int Rating,
    int CategoryId);

public record LookupDto(int Id, string Name, string Extra);
public record ResetPasswordRequest(string Email, string NewPassword); // Extra = code/icon/flag
