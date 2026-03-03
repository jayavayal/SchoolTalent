using SchoolTalent.Application.Interfaces.Repositories;
using SchoolTalent.Application.Interfaces.Services;
using SchoolTalent.Domain.Entities;

namespace SchoolTalent.Application.Services;

public class StudentService : IStudentService
{
    private readonly IUnitOfWork _uow;

    public StudentService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<Student?> GetProfileAsync(int studentId, CancellationToken ct = default)
        => _uow.Students.GetFullProfileAsync(studentId, ct);

    public async Task<Student> CreateAsync(Student student, CancellationToken ct = default)
    {
        await _uow.Students.AddAsync(student, ct);
        await _uow.SaveChangesAsync(ct);
        return student;
    }

    public async Task UpdateAsync(Student student, CancellationToken ct = default)
    {
        _uow.Students.Update(student);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int studentId, CancellationToken ct = default)
    {
        var existing = await _uow.Students.GetByIdAsync(studentId, ct)
            ?? throw new KeyNotFoundException("Student not found.");

        _uow.Students.Remove(existing);
        await _uow.SaveChangesAsync(ct);
    }
}

