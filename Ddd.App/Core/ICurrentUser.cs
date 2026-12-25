namespace Ddd.App.Core;

public interface ICurrentUser
{
    string? UserId { get; }

    string? Username { get; }

    string? Email { get; }

    bool IsAuthenticated { get; }

    bool IsInRole(string role);
}