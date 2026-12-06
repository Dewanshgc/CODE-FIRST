using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StudentTeacher.API.Data;
using StudentTeacher.API.Entities;
using StudentTeacher.API.Exceptions;
using StudentTeacher.API.Interfaces.Repositories;

namespace StudentTeacher.API.Repositories;

public sealed class UserRepository(SchoolDbContext db) : IUserRepository
{
    public Task<User?> FindByEmailAsync(string normalizedEmail, CancellationToken ct)
        => db.Users.AsNoTracking().SingleOrDefaultAsync(user => user.NormalizedEmail == normalizedEmail, ct);

    public Task<User?> FindAsync(int id, CancellationToken ct)
        => db.Users.AsNoTracking().SingleOrDefaultAsync(user => user.UserId == id, ct);

    public async Task AddAsync(User user, CancellationToken ct)
    {
        db.Users.Add(user);
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new ApiException(409, "An account already uses that email address.");
        }
    }
}