using Microsoft.EntityFrameworkCore;
using SchoolTalent.Application.Interfaces.Repositories;
using SchoolTalent.Domain.Entities;
using SchoolTalent.Infrastructure.Data;

namespace SchoolTalent.Infrastructure.Repositories;

public class AchievementRepository : GenericRepository<Achievement>, IAchievementRepository
{
    public AchievementRepository(AppDbContext db) : base(db)
    {
    }

    public async Task<IReadOnlyList<Achievement>> GetByStudentIdAsync(int studentId, CancellationToken ct = default)
        => await _db.Achievements
            .Where(x => x.StudentId == studentId)
            .OrderByDescending(x => x.AchievementDate)
            .AsNoTracking()
            .ToListAsync(ct);
}

