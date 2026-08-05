using hansip87.Auditable.DB.Interfaces;
using hansip87.Auditable.DB.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace hansip87.Auditable.DB.Extensions
{
    public static class DBSetupExtension
    {
        /// <summary>
        /// Sets up the auditable database services by adding the AuditableInterceptor to the service collection. 
        /// Use AddAuditable to add the interceptor to the DbContextOptions.
        /// Use IAuditUser to setup user name manually in case the process is a background process or a console application.
        /// </summary>
        /// <param name="services"></param>
        public static void AddAuditableDBCapability(this IServiceCollection services)
        {
            services.AddScoped<AuditableInterceptor>();
            services.AddScoped<IAuditUser, AuditUserService>();
        }

        /// <summary>
        /// Call this on DBContext setup to add the AuditableInterceptor to the DbContextOptions.
        /// </summary>
        /// <param name="builder"></param>
        /// <param name="services"></param>
        /// <returns></returns>
        public static DbContextOptionsBuilder AddAuditable(this DbContextOptionsBuilder builder,IServiceProvider services)
        {
            return builder.AddInterceptors(services.GetRequiredService<AuditableInterceptor>());
        }
    }
}
