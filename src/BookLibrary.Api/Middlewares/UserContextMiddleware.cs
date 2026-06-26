using BookLibrary.Common;
using BookLibrary.DataAccess;
using BookLibrary.DataAccess.Repositories;

namespace BookLibrary.Api.Middlewares;

public class UserContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IUserRepository userRepository, ILibraryDbContext dbContext, IBusinessContext businessContext)
    {
        var email = context.Request.Headers.TryGetValue("UserName", out var values) ? values.Single()! : throw new UnauthorizedAccessException();

        var user = await userRepository.GetOrCreateByEmailAsync(email, context.RequestAborted);
        await dbContext.SaveChangesAsync(context.RequestAborted);
        businessContext.SetUser(email, user.Id);

        await next(context);
    }
}
