using Microsoft.Extensions.DependencyInjection;
using SchoolTalent.Application.Interfaces.Repositories;
using SchoolTalent.Application.Interfaces.Services;
using SchoolTalent.Application.Services;
using SchoolTalent.Infrastructure.Repositories;
using SchoolTalent.Infrastructure.Services;

namespace SchoolTalent.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<ITalentRepository, TalentRepository>();
        services.AddScoped<IAchievementRepository, AchievementRepository>();
        services.AddScoped<IPortfolioRepository, PortfolioRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();

        return services;
    }
}
