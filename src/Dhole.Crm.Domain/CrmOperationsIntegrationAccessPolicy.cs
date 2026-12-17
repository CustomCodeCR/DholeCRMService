using System.Security.Cryptography;
using System.Text;

namespace Dhole.Crm.Domain;

/// <summary>Technical projection permission does not grant CRM read-all or any user permission.</summary>
public static class CrmOperationsIntegrationAccessPolicy
{
    public const string AcceptanceProjectionScope = "dhole.crm.internal.operations-acceptance.read";

    public static bool HasAcceptanceProjectionScope(IEnumerable<string?>? scopes) =>
        scopes?.Any(scope => string.Equals(scope, AcceptanceProjectionScope, StringComparison.Ordinal)) == true;

    public static bool HasServiceKey(string? expected, string? provided)
    {
        if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrWhiteSpace(provided))
            return false;
        var left = Encoding.UTF8.GetBytes(expected);
        var right = Encoding.UTF8.GetBytes(provided);
        return left.Length == right.Length &&
            CryptographicOperations.FixedTimeEquals(left, right);
    }

    public static bool IsAuthorized(bool isActive, IEnumerable<string>? scopes) =>
        isActive && scopes?.Contains("crm.account.read-all",
            StringComparer.OrdinalIgnoreCase) == true;
}
