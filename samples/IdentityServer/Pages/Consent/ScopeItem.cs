namespace IdentityServer.Pages.Consent;

public sealed record ScopeItem(string Name, string DisplayName, bool Required, bool Checked);
