namespace SchoolTalent.Application.Interfaces.Repositories;

public interface IUnitOfWork : IDisposable
{
    IStudentRepository Students { get; }
    ITalentRepository Talents { get; }
    IAchievementRepository Achievements { get; }
    IPortfolioRepository Portfolio { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

