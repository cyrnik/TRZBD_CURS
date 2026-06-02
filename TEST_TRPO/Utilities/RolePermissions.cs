using System.Security.Claims;

namespace TEST_TRPO.Utilities
{
    public static class RolePermissions
    {
        // Роли из карты навигации
        public const string Admin = "Администратор";
        public const string Accountant = "Бухгалтер";
        public const string Lawyer = "Юрист";
        public const string Agent = "Страховой агент";
        public const string Manager = "Руководитель";

        // Права доступа к разделам
        public static readonly Dictionary<string, string[]> Permissions = new()
        {
            // Страховой агент (красный)
            [Agent] = new[] { "Policies", "PolicyTypes", "Contracts", "Templates" },

            // Юрист (синий)
            [Lawyer] = new[] { "Clients", "Contracts", "Templates" },

            // Бухгалтер (зелёный)
            [Accountant] = new[] { "FinancialTransactions" },

            // Руководитель (оранжевый)
            [Manager] = new[] { "InsuranceEvents" },

            // Администратор (бежевый) — всё
            [Admin] = new[] { "Policies", "Clients", "FinancialTransactions", "Contracts", "InsuranceEvents", "Users", "Roles", "PolicyTypes", "Templates" }
        };

        public static bool HasAccess(ClaimsPrincipal user, string controller)
        {
            if (!user.Identity?.IsAuthenticated ?? true) return false;

            var role = user.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(role)) return false;

            if (Permissions.TryGetValue(role, out var allowed))
            {
                return allowed.Contains(controller);
            }

            return false;
        }

        public static bool IsAdmin(ClaimsPrincipal user)
        {
            var role = user.FindFirst(ClaimTypes.Role)?.Value;
            return role == Admin;
        }
    }
}
