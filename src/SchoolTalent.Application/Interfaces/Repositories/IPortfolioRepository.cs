using SchoolTalent.Domain.Entities;

namespace SchoolTalent.Application.Interfaces.Repositories;

public interface IPortfolioRepository : IGenericRepository<PortfolioItem>
{
    Task<IReadOnlyList<PortfolioItem>> GetByStudentIdAsync(int studentId, CancellationToken ct = default);
}

