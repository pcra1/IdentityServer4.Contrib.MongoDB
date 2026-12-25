namespace Api;

/// <summary>What the access token says about the caller.</summary>
public sealed record Caller(string? SubjectId, string? ClientId, IReadOnlyList<string> Scopes);
