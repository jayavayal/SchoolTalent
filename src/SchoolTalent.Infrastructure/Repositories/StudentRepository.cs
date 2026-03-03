using Microsoft.EntityFrameworkCore;
using SchoolTalent.Application.Interfaces.Repositories;
using SchoolTalent.Domain.Entities;
using SchoolTalent.Infrastructure.Data;

namespace SchoolTalent.Infrastructure.Repositories;

public class StudentRepository : GenericRepository<Student>, IStudentRepository
{
    public StudentRepository(AppDbContext db) : base(db)
    {
    }

    public Task<Student?> GetByEmailAsync(string email, CancellationToken ct = default)
        => _db.Students.FirstOrDefaultAsync(x => x.Email == email, ct);

    public Task<Student?> GetFullProfileAsync(int studentId, CancellationToken ct = default)
        => _db.Students
            .Include(x => x.Talents)
            .Include(x => x.Achievements)
            .Include(x => x.PortfolioItems)
            .Include(x => x.AuditionProfile)
            .FirstOrDefaultAsync(x => x.StudentId == studentId, ct);
}

