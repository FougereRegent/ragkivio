using Ragkivio.Graphql.Endpoints.Documents;

namespace Ragkivio.Graphql.Endpoints;

public static class EndpointsConfiguration
{
    extension(RouteGroupBuilder group)
    {
        public RouteGroupBuilder MapEndpoints()
        {
            group.AddEndpointFilter<UserProviderFilter>();
            group.MapDocuments();
            return group;
        }
    }
}