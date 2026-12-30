namespace Dhole.Crm.Domain;

/// <summary>Server-side CRM account category policy. Never trust a caller's category without its scope.</summary>
public static class AccountCategoryPolicy
{
    public const string CustomerRelationshipCode = "Cliente";

    public static bool HasCustomerRelationship(string? relationships) =>
        relationships?.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Contains(CustomerRelationshipCode, StringComparer.OrdinalIgnoreCase) == true;

    public static bool ValidForRelationship(string type, string? code, string? relationships) =>
        HasCustomerRelationship(relationships) ? Valid(type, code) : type is "CUSTOMER" or "NVOCC" or "LITTLE";

    public static string DefaultCategory(string type) => type switch
    {
        "CUSTOMER" => "D",
        "NVOCC" => "B",
        "LITTLE" => "A",
        _ => "D"
    };

    public static string ResolveOnCreate(string type, string requestedCode, bool canAssign) =>
        canAssign ? requestedCode : DefaultCategory(type);

    public static bool CanUpdate(string existingType, string existingCode,
        string requestedType, string requestedCode, bool canAssign, bool categoryApplies = true) =>
        canAssign || (existingType == requestedType && (!categoryApplies || existingCode == requestedCode));

    public static bool Valid(string type, string? code) =>
        code is { Length: 1 } &&
        ((type == "CUSTOMER" && "ABCD".Contains(code, StringComparison.Ordinal)) ||
         (type == "NVOCC" && "AB".Contains(code, StringComparison.Ordinal)) ||
         (type == "LITTLE" && code == "A"));
}
