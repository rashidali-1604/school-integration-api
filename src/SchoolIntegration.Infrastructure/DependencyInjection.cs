using System.Threading.Channels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SchoolIntegration.Application.Interfaces;
using SchoolIntegration.Application.Repositories;
using SchoolIntegration.Infrastructure.Context;
using SchoolIntegration.Infrastructure.Events;
using SchoolIntegration.Infrastructure.Repositories;
using SchoolIntegration.Infrastructure.Services;

namespace SchoolIntegration.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Default")
                ?? "Data Source=schoolintegration.db";

            services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            services.AddSingleton<IClock, SystemClock>();

            services.AddSingleton(_ => Channel.CreateUnbounded<object>(new UnboundedChannelOptions
            {
                SingleReader = true,
                SingleWriter = false
            }));
            services.AddSingleton<IEventPublisher, ChannelEventPublisher>();
            services.AddHostedService<StudentImportCompletedHandler>();

            return services;
        }
    }
}
