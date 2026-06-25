using BookLibrary.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace BookLibrary.DataAccess;

public interface ILibraryDbContext
{
    DbSet<User> Users { get; }
    DbSet<Genre> Genres { get; }
    DbSet<Book> Books { get; }
    DbSet<StockItem> StockItems { get; }
    DbSet<Loan> Loans { get; }
    DatabaseFacade Database { get; }
    ChangeTracker ChangeTracker { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
