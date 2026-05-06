using Microsoft.AspNetCore.Mvc;
using APID04.Models;
using APID04.Services;

namespace APID04.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AccountController : ControllerBase
{
    private readonly UserStore _userStore;
    private readonly TokenService _tokenService;

    public AccountController(UserStore userStore, TokenService tokenService)
    {
        _userStore = userStore;
        _tokenService = tokenService;
    }

    [HttpPost("register/admin")]
    public IActionResult RegisterAdmin(RegisterRequest request)
    {
        return RegisterWithRole(request, UserRole.Admin);
    }

    [HttpPost("register/student")]
    public IActionResult RegisterStudent(RegisterRequest request)
    {
        return RegisterWithRole(request, UserRole.Student);
    }

    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        if (!_userStore.TryValidate(request.UserName, request.Password, out var user) || user is null)
        {
            return Unauthorized();
        }

        var token = _tokenService.CreateToken(user);
        return new LoginResponse { Token = token, Role = user.Role };
    }

    private IActionResult RegisterWithRole(RegisterRequest request, UserRole role)
    {
        if (_userStore.UserExists(request.UserName))
        {
            return Conflict("User already exists.");
        }

        _userStore.CreateUser(request.UserName, request.Password, role);
        return Ok();
    }
}
