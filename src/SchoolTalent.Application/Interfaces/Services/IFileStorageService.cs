using Microsoft.AspNetCore.Http;

namespace SchoolTalent.Application.Interfaces.Services;

public interface IFileStorageService
{
    Task<string> SaveAsync(IFormFile file, string folder, CancellationToken ct = default);
    Task DeleteAsync(string relativePath, CancellationToken ct = default);
}

