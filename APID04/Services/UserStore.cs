using System.Collections.Concurrent;
using Microsoft.AspNetCore.Identity;
using APID04.Models;

namespace APID04.Services;

public sealed class UserStore
{
    private readonly ConcurrentDictionary<string, UserAccount> _users = new(StringComparer.OrdinalIgnoreCase);
    private readonly PasswordHasher<UserAccount> _passwordHasher = new();

    public bool UserExists(string userName) => _users.ContainsKey(userName);

    public UserAccount CreateUser(string userName, string password, UserRole role)
    {
        var user = new UserAccount
        {
            UserName = userName,
            Role = role,
            PasswordHash = string.Empty
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, password);
        if (!_users.TryAdd(user.UserName, user))
        {
            throw new InvalidOperationException("User already exists.");
        }

        return user;
    }

    public bool TryValidate(string userName, string password, out UserAccount? user)
    {
        user = null;
        if (!_users.TryGetValue(userName, out var existing))
        {
            return false;
        }

        var result = _passwordHasher.VerifyHashedPassword(existing, existing.PasswordHash, password);
        if (result == PasswordVerificationResult.Success)
        {
            user = existing;
            return true;
        }

        return false;
    }
}
