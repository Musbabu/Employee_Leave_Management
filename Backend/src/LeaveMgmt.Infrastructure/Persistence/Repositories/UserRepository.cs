using LeaveMgmt.Domain.Entities;
using LeaveMgmt.Domain.Interfaces;
using LeaveMgmt.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LeaveMgmt.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;

    public Task<User?> GetByEmailAsync(string email) =>
        _db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public Task<User?> GetByIdAsync(int id) =>
        _db.Users.FirstOrDefaultAsync(u => u.Id == id);

    public Task<int> CountByRoleAsync(string role) =>
        _db.Users.CountAsync(u => u.Role == role);

    public Task<bool> AnyAsync() => _db.Users.AnyAsync();

    public async Task AddRangeAsync(IEnumerable<User> users)
    {
        _db.Users.AddRange(users);
        await _db.SaveChangesAsync();
    }
}
