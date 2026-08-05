using hansip87.Auditable.DB.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace hansip87.Auditable.DB.Services
{
    public sealed class AuditableInterceptor(
    IAuditUser auditUser)
    : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            SetAuditableDate(eventData.Context);
            return result;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            SetAuditableDate(eventData.Context);
            return ValueTask.FromResult(result);
        }

        private void SetAuditableDate(DbContext? context)
        {
            if (context is null)
                return;

            var tenantEntries = context.ChangeTracker.Entries()
            .Where(e => (e.State == EntityState.Added || e.State == EntityState.Modified)
                     && e.Entity is IAuditableEntity)
            .ToList();

            var now = DateTime.UtcNow;
            var userName = auditUser.UserName ?? "SYSTEM";

            foreach (var entry in tenantEntries)
            {
                var tenantEntity = (IAuditableEntity)entry.Entity;
                switch (entry.State)
                {
                    case EntityState.Added:
                        tenantEntity.CreatedDate = now;
                        tenantEntity.CreatedBy = userName;
                        break;

                    case EntityState.Modified:
                        tenantEntity.ModifiedDate = now;
                        tenantEntity.ModifiedBy = userName;
                        break;
                }
            }
        }
    }
}
