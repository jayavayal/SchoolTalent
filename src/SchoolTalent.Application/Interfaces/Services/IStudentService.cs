using SchoolTalent.Domain.Entities;

namespace SchoolTalent.Application.Interfaces.Services;

public interface IStudentService
{
    Task<Student?> GetProfileAsync(int studentId, CancellationToken ct = default);
    Task<Student> CreateAsync(Student student, CancellationToken ct = default);
    Task UpdateAsync(Student student, CancellationToken ct = default);
    Task DeleteAsync(int studentId, CancellationToken ct = default);
}

