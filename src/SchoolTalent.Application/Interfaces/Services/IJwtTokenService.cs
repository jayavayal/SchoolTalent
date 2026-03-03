using Microsoft.AspNetCore.Identity;
using SchoolTalent.Domain.Entities;
using SchoolTalent.Application.Models;

namespace SchoolTalent.Application.Interfaces.Services;

public interface IJwtTokenService
{
    JwtTokenResult CreateToken(IdentityUser user, Student student);
}
