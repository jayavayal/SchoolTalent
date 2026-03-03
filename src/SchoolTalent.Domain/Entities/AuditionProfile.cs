namespace SchoolTalent.Domain.Entities;

public class AuditionProfile
{
    public int ProfileId { get; set; }
    public int StudentId { get; set; }
    public bool IsPublic { get; set; }
    public string? Tagline { get; set; }
    public string? AvailableFor { get; set; }
    public string? SocialLinks { get; set; }
    public DateTime LastUpdated { get; set; }

    public Student Student { get; set; } = null!;
}

