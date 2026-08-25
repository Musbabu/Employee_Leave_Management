using LeaveMgmt.Application.DTOs;
using LeaveMgmt.Application.Interfaces;
using LeaveMgmt.Domain.Interfaces;

namespace LeaveMgmt.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtService _jwt;

    public AuthService(IUserRepository users, IPasswordHasher hasher, IJwtService jwt)
    {
        _users = users;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<LoginResultDto> LoginAsync(string email, string password)
    {
        var user = await _users.GetByEmailAsync(email);
        if (user == null || !user.IsActive || !_hasher.Verify(password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password");

        var token = _jwt.GenerateToken(user);
        return new LoginResultDto(token, new UserDto(user.Id, user.Name, user.Email, user.Role));
    }
}
