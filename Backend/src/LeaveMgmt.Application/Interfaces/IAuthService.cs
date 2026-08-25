using LeaveMgmt.Application.DTOs;

namespace LeaveMgmt.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResultDto> LoginAsync(string email, string password);
}
