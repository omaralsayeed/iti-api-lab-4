namespace APID04.Models;

public sealed class LoginResponse
{
    public required string Token { get; init; }
    public required UserRole Role { get; init; }
}
