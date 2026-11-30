using Ragkivio.Application.User.Services;
using Ragkivio.Domain.User;
using System.Security.Claims;

namespace Ragkivio.Graphql.Endpoints.Documents;

public sealed class UserProviderFilter(IUserProvider userProvider, IUserRepository userRepository) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var sub = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
        if (sub is null) {
            return Results.Unauthorized();
        }
        
        var user = await userRepository.GetUserByAuthIdAsync(sub.Value);
        if(user is null) 
            return Results.Unauthorized();

        userProvider.SetCurrentUser(user);

        return await next.Invoke(context);
    }
}