using Microsoft.EntityFrameworkCore;
using SchoolTalent.Application.Interfaces.Repositories;
using SchoolTalent.Domain.Entities;
using SchoolTalent.Domain.Enums;
using SchoolTalent.Infrastructure.Data;

namespace SchoolTalent.Infrastructure.Repositories;

public class TalentRepository : GenericRepository<Talent>, ITalentRepository
{
    public TalentRepository(AppDbContext db) : base(db)
    {
    }

    public async Task<IReadOnlyList<Talent>> GetByStudentIdAsync(int studentId, CancellationToken ct = default)
        => await _db.Talents.Where(x => x.StudentId == studentId).AsNoTracking().ToListAsync(ct);

    public async Task<IReadOnlyList<Talent>> GetByCategoryAsync(TalentCategory category, CancellationToken ct = default)
        => await _db.Talents.Where(x => x.Category == category).AsNoTracking().ToListAsync(ct);
}

