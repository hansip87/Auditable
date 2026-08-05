using hansip87.Auditable.DB.Interfaces;
using hansip87.Auditable.DB.Services;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace hansip87.Auditable.DB.Extensions
{
    public static class DBSetupExtension
    {
        /// <summary>
        /// Sets up the auditable database services by adding the AuditableInterceptor to the service collection. 
        /// Use sp.GetService&lt;IInterceptor&gt;() to get the interceptor instance.
        /// Use IAuditUser to setup user name manually in case the process is a background process or a console application.
        /// </summary>
        /// <param name="services"></param>
        public static void SetupAuditableDB(this IServiceCollection services)
        {
            services.AddScoped<AuditableInterceptor>();
            services.AddScoped<IInterceptor>(sp =>
                sp.GetRequiredService<AuditableInterceptor>());
            services.AddScoped<IAuditUser, AuditUserService>();
        }
    }
}
