using BookLibrary.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.DataAccess.Repositories;

public class UserRepository(ILibraryDbContext dbContext) : IUserRepository
{
    public async Task<int> GetOrCreateByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var existingId = await dbContext.Users
            .Where(u => u.Email == email)
            .Select(u => u.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (existingId != 0)
        {
            return existingId;
        }

        // Saves immediately: this runs inside UserContextMiddleware, before TransactionMiddleware
        // opens its transaction, and before BusinessContext.Username exists to stamp CreatedBy via the usual flow.
        var user = new User
        {
            Email = email,
            CreatedBy = email,
            CreatedUtc = DateTime.UtcNow
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
