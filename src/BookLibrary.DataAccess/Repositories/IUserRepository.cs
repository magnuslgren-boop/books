using BookLibrary.DataAccess.Entities;

namespace BookLibrary.DataAccess.Repositories;

public interface IUserRepository
{
    Task<User> GetOrCreateByEmailAsync(string email, CancellationToken cancellationToken);
}
