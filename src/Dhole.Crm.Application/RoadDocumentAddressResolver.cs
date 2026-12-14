namespace Dhole.Crm.Application;

public static class RoadDocumentAddressResolver
{
    // Existing CRM address types are BILLING, WORK and OTHER (custom values also supported).
    // Ambiguity at the preferred type must not silently select another address.
    public static string Resolve(IEnumerable<(string Type, string Text)> addresses)
    {
        var candidates = addresses.Where(a => !string.IsNullOrWhiteSpace(a.Text))
            .Select(a => (Type: a.Type?.Trim().ToUpperInvariant() ?? "", Text: a.Text.Trim())).ToArray();
        foreach (var type in new[] { "BILLING", "WORK" })
        {
            var preferred = candidates.Where(a => a.Type == type).Select(a => a.Text)
                .Distinct(StringComparer.Ordinal).ToArray();
            if (preferred.Length > 0) return preferred.Length == 1 ? preferred[0] : "";
        }
        var all = candidates.Select(a => a.Text).Distinct(StringComparer.Ordinal).ToArray();
        return all.Length == 1 ? all[0] : "";
    }
}
