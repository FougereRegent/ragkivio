using HotChocolate.Resolvers;
using Ragkivio.Application.User;
using Ragkivio.Graphql.Common;
using Ragkivio.Graphql.Middleware;
using UserDomain = Ragkivio.Domain.User.User;

namespace Ragkivio.Graphql.Types.User;

public static class UserMeQueryCls
{
    extension(IObjectTypeDescriptor<Query> descriptor)
    {
        public IObjectTypeDescriptor<Query> Me()
        {
            descriptor.Field("me")
                .Use<CurrentUserMiddleware>()
                .Resolve(HandleAsync)
                .Type<UserType>();
            return descriptor;
        }
    }

    private static UserDomain HandleAsync(IResolverContext ctx) {
        var userMeUseCase = ctx.RequestServices.GetRequiredService<MeUserUseCase>();
        var resultUser = userMeUseCase.Handle();
        return resultUser.UnwrapOrThrow();
    }
}