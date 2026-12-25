using System.Security.Claims;
using Open.IdentityServer;
using Open.IdentityServer.Test;

namespace IdentityServer.Configuration;

/// <summary>In-memory users for development. The MongoDB package does not store users.</summary>
public static class SampleUsers
{
    public static List<TestUser> All { get; } =
    [
        Create("1", "alice", "Alice Smith"),
        Create("2", "bob", "Bob Smith"),
    ];

    private static TestUser Create(string subjectId, string username, string name) => new()
    {
        SubjectId = subjectId,
        Username = username,
        Password = username,
        Claims =
        {
            new Claim(JwtClaimTypes.Name, name),
            new Claim(JwtClaimTypes.Email, $"{username}@example.com"),
        },
    };
}
