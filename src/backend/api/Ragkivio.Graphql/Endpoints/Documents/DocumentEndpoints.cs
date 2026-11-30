namespace Ragkivio.Graphql.Endpoints.Documents;

using Microsoft.AspNetCore.Mvc;
using Ragkivio.Application.Document.Services;

public static class DocumentsEndpoints
{
    extension(RouteGroupBuilder group)
    {
        public RouteGroupBuilder MapDocuments()
        {
            var documentGroup = group.MapGroup("/document");
            documentGroup.MapGet("/{id:guid}", HandleAsync);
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