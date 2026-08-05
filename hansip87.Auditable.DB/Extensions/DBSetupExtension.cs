using hansip87.Auditable.DB.Interfaces;
using hansip87.Auditable.DB.Services;
using Microsoft.Extensions.DependencyInjection;

namespace hansip87.Auditable.DB.Extensions
{
    public static class DBSetupExtension
    {
        public static void SetupAuditableDB(this IServiceCollection services)
        {
            services.AddScoped<AuditableInterceptor>();
            services.AddScoped<IAuditUser, AuditUserService>();
        }
    }
}
