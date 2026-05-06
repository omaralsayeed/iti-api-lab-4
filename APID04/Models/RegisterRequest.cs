namespace APID04.Models;

public sealed class RegisterRequest
{
    public required string UserName { get; init; }
    public required string Password { get; init; }
}
