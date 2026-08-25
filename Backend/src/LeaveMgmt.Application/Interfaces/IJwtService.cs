using LeaveMgmt.Domain.Entities;

namespace LeaveMgmt.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
