using SchoolTalent.Domain.Enums;

namespace SchoolTalent.API.DTOs;

public sealed class TalentCreateRequest
{
    public int StudentId { get; set; }
    public string TalentName { get; set; } = string.Empty;
    public TalentCategory Category { get; set; }
    public string? Description { get; set; }
    public byte? ProficiencyLevel { get; set; }
    public decimal? YearsOfExperience { get; set; }
    public string? VideoUrl { get; set; }
}

public sealed class TalentUpdateRequest : TalentCreateRequest
{
}

public sealed class TalentResponse
{
    public int TalentId { get; set; }
    public int StudentId { get; set; }
    public string TalentName { get; set; } = string.Empty;
    public TalentCategory Category { get; set; }
    public string? Description { get; set; }
    public byte? ProficiencyLevel { get; set; }
    public decimal? YearsOfExperience { get; set; }
    public string? VideoUrl { get; set; }
}

