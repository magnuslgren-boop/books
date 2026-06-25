using BookLibrary.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.DataAccess.Middlewares;

public class TransactionMiddleware(RequestDelegate next)
{
    // The response is buffered so it only reaches the client after a successful commit.
    // Without this, MVC writes the response (inside next()) before this middleware
    // gets a chance to save/commit, so a failed SaveChanges could not turn into a 4xx/5xx
    // for a response the client already received as 200 OK.
    public async Task InvokeAsync(HttpContext context, ILibraryDbContext dbContext, IBusinessContext businessContext)
    {
        var originalBody = context.Response.Body;
        using var bufferedBody = new MemoryStream();
        context.Response.Body = bufferedBody;

        await using var transaction = await dbContext.Database.BeginTransactionAsync(context.RequestAborted);

        try
        {
            await next(context);
            StampAuditFields(dbContext, businessContext.Username);
            await dbContext.SaveChangesAsync(context.RequestAborted);
            await transaction.CommitAsync(context.RequestAborted);

            context.Response.Body = originalBody;
            bufferedBody.Seek(0, SeekOrigin.Begin);
            await bufferedBody.CopyToAsync(originalBody, context.RequestAborted);
        }
        catch
        {
            await transaction.RollbackAsync(context.RequestAborted);
            context.Response.Body = originalBody;
            throw;
        }
    }

    private static readonly Dictionary<EntityState, Action<IAuditableEntity, string, DateTime>> AuditStampers = new()
    {
        [EntityState.Added]    = (e, by, now) => { e.CreatedBy = by; e.CreatedUtc = now; },
        [EntityState.Modified] = (e, by, now) => { e.UpdatedBy = by; e.UpdatedUtc = now; },
    };

    private static void StampAuditFields(ILibraryDbContext dbContext, string username)
    {
        var now = DateTime.UtcNow;
        foreach (var entry in dbContext.ChangeTracker.Entries<IAuditableEntity>())
            AuditStampers.GetValueOrDefault(entry.State)?.Invoke(entry.Entity, username, now);
    }
}
