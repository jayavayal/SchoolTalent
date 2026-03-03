using SchoolTalent.Application.Interfaces.Repositories;
using SchoolTalent.Infrastructure.Data;

namespace SchoolTalent.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;

    public IStudentRepository Students { get; }
    public ITalentRepository Talents { get; }
    public IAchievementRepository Achievements { get; }
    public IPortfolioRepository Portfolio { get; }

    public UnitOfWork(
        AppDbContext db,
        IStudentRepository students,
        ITalentRepository talents,
        IAchievementRepository achievements,
        IPortfolioRepository portfolio)
    {
        _db = db;
        Students = students;
        Talents = talents;
        Achievements = achievements;
        Portfolio = portfolio;
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);

    public void Dispose() => _db.Dispose();
}

