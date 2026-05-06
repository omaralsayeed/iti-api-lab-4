namespace APID04.Models;

public sealed class UserAccount
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string UserName { get; init; }
    public required string PasswordHash { get; set; }
    public required UserRole Role { get; init; }
}
