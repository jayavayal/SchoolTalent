using SchoolTalent.Domain.Enums;

namespace SchoolTalent.API.DTOs;

public sealed class AchievementCreateRequest
{
    public int StudentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly AchievementDate { get; set; }
    public string? IssuingOrganization { get; set; }
    public string? CertificateUrl { get; set; }
    public AchievementType AchievementType { get; set; }
}

public sealed class AchievementUpdateRequest : AchievementCreateRequest
{
}

public sealed class AchievementResponse
{
    public int AchievementId { get; set; }
    public int StudentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly AchievementDate { get; set; }
    public string? IssuingOrganization { get; set; }
    public string? CertificateUrl { get; set; }
    public AchievementType AchievementType { get; set; }
}

