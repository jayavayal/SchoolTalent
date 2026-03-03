using Microsoft.EntityFrameworkCore;
using SchoolTalent.Application.Interfaces.Repositories;
using SchoolTalent.Domain.Entities;
using SchoolTalent.Infrastructure.Data;

namespace SchoolTalent.Infrastructure.Repositories;

public class PortfolioRepository : GenericRepository<PortfolioItem>, IPortfolioRepository
{
    public PortfolioRepository(AppDbContext db) : base(db)
    {
    }

    public async Task<IReadOnlyList<PortfolioItem>> GetByStudentIdAsync(int studentId, CancellationToken ct = default)
        => await _db.Portfolio
            .Where(x => x.StudentId == studentId)
            .OrderBy(x => x.DisplayOrder)
            .AsNoTracking()
            .ToListAsync(ct);
}

