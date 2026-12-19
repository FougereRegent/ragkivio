namespace Ragkivio.Graphql.Endpoints.Documents;

using Microsoft.AspNetCore.Mvc;
using Ragkivio.Application.Document.Services;

public static class DocumentsEndpoints
{
    extension(RouteGroupBuilder group)
    {
        public RouteGroupBuilder MapDocuments()
        {
            var documentGroup = group.MapGroup("/document")
                .WithDisplayName("Document")
                .WithDescription("This group is used to handle some request about document");
            documentGroup.MapGet("/{id:guid}", HandleAsync)
                .WithDisplayName("Download a file by id")
                .WithDescription("You can use this endpoint to download file. Pass guid in route parameter")
                .Produces<Stream>(200);
            return group;
        }
    }

    private static async Task<IResult> HandleAsync([FromRoute(Name = "id")] Guid documentId, [FromServices] IDocumentService documentService, CancellationToken token)
    {
        var resultDocument = await documentService.GetDocumentByIdAsync(documentId, token);
        if (resultDocument.IsFailed)
            return Results.BadRequest();

        var document = resultDocument.Value;
        var metadata = document.Metadata;

        return Results.File(fileStream: document.Content, contentType: metadata.MimeType, fileDownloadName: metadata.FileName);
    }
}