using hansip87.Auditable.DB.Interfaces;
using Microsoft.AspNetCore.Http;

namespace hansip87.Auditable.DB.Services
{
    internal sealed class AuditUserService(IHttpContextAccessor httpContextAccessor) : IAuditUser
    {

        private string? _OvdUserName;

        public string? UserName
        {
            get
            {
                if (_OvdUserName is not null)
                    return _OvdUserName;

                var context = httpContextAccessor?.HttpContext;
                if (context == null) return "Unknown";

                var userC = context.User;
                if (userC?.Identity?.IsAuthenticated != true) return "Unknown";

                return userC.Identity?.Name ?? "Unknown";
            }
        }

        public void SetUserName(string userName)
        {
            _OvdUserName = userName;
        }
    }
}
