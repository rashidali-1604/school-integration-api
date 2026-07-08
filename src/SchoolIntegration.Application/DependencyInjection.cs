using Microsoft.Extensions.DependencyInjection;
using SchoolIntegration.Application.Services;

namespace SchoolIntegration.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IStudentImportService, StudentImportService>();
            return services;
        }
    }
}
