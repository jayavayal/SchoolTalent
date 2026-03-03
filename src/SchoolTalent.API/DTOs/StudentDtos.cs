namespace SchoolTalent.API.DTOs;

public sealed class StudentCreateRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public string? School { get; set; }
    public string? GradeYear { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Bio { get; set; }
}

public sealed class StudentUpdateRequest
{
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePhoto { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? School { get; set; }
    public string? GradeYear { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Bio { get; set; }
}

public sealed class StudentResponse
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? ProfilePhoto { get; set; }
    public string? Bio { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? School { get; set; }
    public string? GradeYear { get; set; }
    public string? PhoneNumber { get; set; }
}

