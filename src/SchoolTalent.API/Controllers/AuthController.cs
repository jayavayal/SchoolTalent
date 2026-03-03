using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SchoolTalent.API.DTOs;
using SchoolTalent.Application.Interfaces.Repositories;
using SchoolTalent.Application.Interfaces.Services;
using SchoolTalent.Domain.Entities;

namespace SchoolTalent.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly IUnitOfWork _uow;
    private readonly IJwtTokenService _jwt;
    private readonly IPasswordHasher<Student> _passwordHasher;

    public AuthController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        IUnitOfWork uow,
        IJwtTokenService jwt,
        IPasswordHasher<Student> passwordHasher)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _uow = uow;
        _jwt = jwt;
        _passwordHasher = passwordHasher;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null) return Conflict("Email already exists.");

        var identityUser = new IdentityUser { UserName = request.Email, Email = request.Email };
        var createResult = await _userManager.CreateAsync(identityUser, request.Password);
        if (!createResult.Succeeded)
        {
            return BadRequest(createResult.Errors.Select(x => x.Description));
        }

        var student = new Student
        {
            FullName = request.FullName,
            Email = request.Email,
            CreatedAt = DateTime.UtcNow
        };
        student.PasswordHash = _passwordHasher.HashPassword(student, request.Password);

        await _uow.Students.AddAsync(student, ct);
        await _uow.SaveChangesAsync(ct);

        var token = _jwt.CreateToken(identityUser, student);
        return Ok(new AuthResponse
        {
            Token = token.Token,
            ExpiresAtUtc = token.ExpiresAtUtc,
            StudentId = student.StudentId,
            Email = student.Email
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null) return Unauthorized("Invalid credentials.");

        var signInResult = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!signInResult.Succeeded) return Unauthorized("Invalid credentials.");

        var student = await _uow.Students.GetByEmailAsync(request.Email);
        if (student is null) return Unauthorized("Student account missing.");

        var token = _jwt.CreateToken(user, student);
        return Ok(new AuthResponse
        {
            Token = token.Token,
            ExpiresAtUtc = token.ExpiresAtUtc,
            StudentId = student.StudentId,
            Email = student.Email
        });
    }
}
