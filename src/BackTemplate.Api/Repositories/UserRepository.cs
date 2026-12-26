using BackTemplate.Api.Auth;
using BackTemplate.Api.Data;
using BackTemplate.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BackTemplate.Api.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new EmailAlreadyRegisteredException(user.Email);
        }

        return user;
    }
}
