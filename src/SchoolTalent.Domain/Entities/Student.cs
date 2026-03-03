namespace SchoolTalent.Domain.Entities;

public class Student
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? ProfilePhoto { get; set; }
    public string? Bio { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? School { get; set; }
    public string? GradeYear { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Talent> Talents { get; set; } = new List<Talent>();
    public ICollection<Achievement> Achievements { get; set; } = new List<Achievement>();
    public ICollection<PortfolioItem> PortfolioItems { get; set; } = new List<PortfolioItem>();
    public AuditionProfile? AuditionProfile { get; set; }
}

