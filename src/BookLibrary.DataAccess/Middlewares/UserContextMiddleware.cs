using BookLibrary.Common;
using BookLibrary.DataAccess.Repositories;
using Microsoft.AspNetCore.Http;

namespace BookLibrary.DataAccess.Middlewares;

public class UserContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IUserRepository userRepository, IBusinessContext businessContext)
    {
        var email = context.Request.Headers.TryGetValue("UserName", out var values) ? values.Single()! : throw new UnauthorizedAccessException();

        var userId = await userRepository.GetOrCreateByEmailAsync(email, context.RequestAborted);
        businessContext.SetUser(email, userId);

        await next(context);
    }
}
