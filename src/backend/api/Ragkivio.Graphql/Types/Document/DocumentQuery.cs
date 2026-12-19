using Ragkivio.Application.Document.Services;
using Ragkivio.Graphql.Middleware;

namespace Ragkivio.Graphql.Types.Document;

public static class DocumentQuery
{
    extension(IObjectTypeDescriptor<Query> descriptor)
    {
        public IObjectTypeDescriptor<Query> Documents()
        {
            descriptor.Field("documents")
                .Use<CurrentUserMiddleware>()
                .UseFiltering()
                .UseSorting()
                .UsePaging(options: GraphqlOptions.DefaultPaggingOptions)
                .Resolve(ctx =>
                {
                    var documentService = ctx.RequestServices.GetRequiredService<IDocumentService>();
                    return documentService.GetAll();
                });
            return descriptor;
        }
    }
}