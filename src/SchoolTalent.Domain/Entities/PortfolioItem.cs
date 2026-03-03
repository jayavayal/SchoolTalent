using SchoolTalent.Domain.Enums;

namespace SchoolTalent.Domain.Entities;

public class PortfolioItem
{
    public int PortfolioId { get; set; }
    public int StudentId { get; set; }
    public MediaType MediaType { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime UploadedAt { get; set; }

    public Student Student { get; set; } = null!;
}

