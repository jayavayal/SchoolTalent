using SchoolTalent.Domain.Enums;

namespace SchoolTalent.Domain.Entities;

public class Talent
{
    public int TalentId { get; set; }
    public int StudentId { get; set; }
    public string TalentName { get; set; } = string.Empty;
    public TalentCategory Category { get; set; }
    public string? Description { get; set; }
    public byte? ProficiencyLevel { get; set; }
    public decimal? YearsOfExperience { get; set; }
    public string? VideoUrl { get; set; }
    public DateTime CreatedAt { get; set; }

    public Student Student { get; set; } = null!;
}

