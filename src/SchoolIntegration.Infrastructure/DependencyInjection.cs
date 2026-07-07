using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolIntegration.Application.Abstractions;
using SchoolIntegration.Infrastructure.Events;
using SchoolIntegration.Infrastructure.Persistence;

namespace SchoolIntegration.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString("Default")
            ?? "Data Source=schoolintegration.db";

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));

        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IImportRepository, ImportRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IClock, SystemClock>();

        services.AddSingleton(_ => Channel.CreateUnbounded<object>(new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false
        }));
        services.AddSingleton<IEventPublisher, ChannelEventPublisher>();
        services.AddHostedService<StudentImportCompletedLogger>();

        return services;
    }
}
