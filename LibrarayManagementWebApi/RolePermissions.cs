using Shared.Enums;
using Shared.Helpers;

namespace API
{
    public static class RolePermissions
    {
        private static readonly Dictionary<Roles, HashSet<Permissions>> _permissions = new()
        {
            {
                Roles.Admin,
                new HashSet<Permissions>
                {
                    Permissions.MemberRead,
                    Permissions.MemberCreate,
                    Permissions.MemberUpdate,
                    Permissions.MemberDelete
                }
            },

            {
                Roles.User,
                new HashSet<Permissions>
                {
                    Permissions.MemberRead,
                    Permissions.MemberUpdate
                }
            }
        };

        public static bool HasPermission(Roles role, Permissions permission)
        {
            return _permissions.TryGetValue(role, out var permissions)
                   && permissions.Contains(permission);
        }
    }
}