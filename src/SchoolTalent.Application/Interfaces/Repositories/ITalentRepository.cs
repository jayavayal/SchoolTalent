using SchoolTalent.Domain.Entities;
using SchoolTalent.Domain.Enums;

namespace SchoolTalent.Application.Interfaces.Repositories;

public interface ITalentRepository : IGenericRepository<Talent>
{
    Task<IReadOnlyList<Talent>> GetByStudentIdAsync(int studentId, CancellationToken ct = default);
    Task<IReadOnlyList<Talent>> GetByCategoryAsync(TalentCategory category, CancellationToken ct = default);
}

