namespace Ragkivio.Graphql.Types.Project;

using HotChocolate.Resolvers;
using Ragkivio.Graphql.Middleware;
using Ragkivio.Domain.Project;
using Ragkivio.Application.Project;
using Ragkivio.Application.Project.Dto;
using Ragkivio.Graphql.Common;

public static class ProjectRemoveDocumentMutation
{
    private const string input = "input";

    extension(IObjectTypeDescriptor<Mutation> descriptor)
    {

        public IObjectTypeDescriptor<Mutation> ProjectsRemoveDocuments()
        {
            descriptor.Field("projectsRemoveDocuments")
                .Argument(input, a => a.Type<ListType<RemoveDocumentRequestType>>())
                .Use<CurrentUserMiddleware>()
                .Resolve(HandleAsync);
            return descriptor;
        }
    }

    private static async Task<List<Project>> HandleAsync(IResolverContext ctx)
    {
        var projectRemoveDocumentUseCase = ctx.RequestServices.GetRequiredService<RemoveDocumentUseCase>();
        var inputs = ctx.ArgumentValue<List<RemoveDocumentRequest>>(input);
        var result = await projectRemoveDocumentUseCase.HandleAsync(inputs, ctx.RequestAborted);

        return result.UnwrapOrThrow();
    }
}
