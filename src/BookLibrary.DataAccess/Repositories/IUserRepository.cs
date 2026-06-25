namespace BookLibrary.DataAccess.Repositories;

public interface IUserRepository
{
    Task<int> GetOrCreateByEmailAsync(string email, CancellationToken cancellationToken);
}
