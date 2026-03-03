using SchoolTalent.Domain.Entities;

namespace SchoolTalent.Application.Interfaces.Repositories;

public interface IStudentRepository : IGenericRepository<Student>
{
    Task<Student?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<Student?> GetFullProfileAsync(int studentId, CancellationToken ct = default);
}

