namespace Ragkivio.Graphql.Types.Document;

using HotChocolate.Resolvers;
using Ragkivio.Application.Document;
using Ragkivio.Application.Document.Dto;
using Ragkivio.Domain.Document;
using Ragkivio.Graphql.Common;
using Ragkivio.Graphql.Middleware;

public static class DocumentCreateMutation
{
    extension(IObjectTypeDescriptor<Mutation> descriptor)
    {
        public IObjectTypeDescriptor<Mutation> CreateDocument()
        {
            descriptor.Field("createDocument")
                .Argument("input", a => a.Type<CreateDocumentType>())
                .Use<CurrentUserMiddleware>()
                .Resolve(HandleAsync)
                .Type<DocumentType>();
            return descriptor;
        }
    }

    private static async Task<Document> HandleAsync(IResolverContext ctx)
    {
        var createDocumentUseCase = ctx.RequestServices.GetRequiredService<CreateDocumentUseCase>();
        var input = ctx.ArgumentValue<CreateDocumentInput>("input");
        var file = input.File;
        using var currentFileStream = new MemoryStream();

        await file.CopyToAsync(currentFileStream, ctx.RequestAborted);

        var createDocumentRequest = new CreateDocumentRequest(
                Title: input.Name ?? file.Name,
                FileName: file.Name,
                ProjectId: input.ProjectId,
                Content: currentFileStream
                );

        var result = await createDocumentUseCase.HandleAsync(
                input: createDocumentRequest,
                token: ctx.RequestAborted
                );

        return result.UnwrapOrThrow();
    }
}