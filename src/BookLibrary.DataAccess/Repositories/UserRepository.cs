using BookLibrary.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.DataAccess.Repositories;

public class UserRepository(ILibraryDbContext dbContext) : IUserRepository
{
    public async Task<User> GetOrCreateByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var existing = await dbContext.Users
            .Where(u => u.Email == email)
            .FirstOrDefaultAsync(cancellationToken);

        if (existing != null)
            return existing;

        var user = new User
        {
            Email = email,
            CreatedBy = email,
            CreatedUtc = DateTime.UtcNow
        };

        dbContext.Users.Add(user);
        return user;
    }
}
