using SchoolTalent.Domain.Enums;

namespace SchoolTalent.Domain.Entities;

public class Achievement
{
    public int AchievementId { get; set; }
    public int StudentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly AchievementDate { get; set; }
    public string? IssuingOrganization { get; set; }
    public string? CertificateUrl { get; set; }
    public AchievementType AchievementType { get; set; }

    public Student Student { get; set; } = null!;
}

