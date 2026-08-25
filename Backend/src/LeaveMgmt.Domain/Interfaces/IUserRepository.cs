using LeaveMgmt.Domain.Entities;

namespace LeaveMgmt.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int id);
    Task<int> CountByRoleAsync(string role);
    Task<bool> AnyAsync();
    Task AddRangeAsync(IEnumerable<User> users);
}
