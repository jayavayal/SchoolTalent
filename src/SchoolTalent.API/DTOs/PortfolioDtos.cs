using SchoolTalent.Domain.Enums;

namespace SchoolTalent.API.DTOs;

public sealed class PortfolioCreateRequest
{
    public int StudentId { get; set; }
    public MediaType MediaType { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public int DisplayOrder { get; set; }
}

public sealed class PortfolioUpdateRequest : PortfolioCreateRequest
{
}

public sealed class PortfolioResponse
{
    public int PortfolioId { get; set; }
    public int StudentId { get; set; }
    public MediaType MediaType { get; set; }
    public string MediaUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public int DisplayOrder { get; set; }
}

