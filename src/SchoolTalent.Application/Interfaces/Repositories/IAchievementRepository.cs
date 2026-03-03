using SchoolTalent.Domain.Entities;

namespace SchoolTalent.Application.Interfaces.Repositories;

public interface IAchievementRepository : IGenericRepository<Achievement>
{
    Task<IReadOnlyList<Achievement>> GetByStudentIdAsync(int studentId, CancellationToken ct = default);
}

