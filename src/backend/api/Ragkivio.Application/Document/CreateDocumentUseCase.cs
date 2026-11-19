namespace Ragkivio.Application.Document;

using FluentResults;
using Ragkivio.Application.Common;
using Ragkivio.Application.Document.Dto;
using Ragkivio.Domain.Document;
using Ragkivio.Application.Common.Errors;
using Ragkivio.Application.Document.Services;
using Ragkivio.Domain.Document.DomainEvent;

public sealed class CreateDocumentUseCase(IDocumentRepository documentRepository,
        IDocumentService documentService,
        IUnitOfWork unitOfWork) : IUseCaseAsync<Document, CreateDocumentRequest>
{
    private const string ressource = "document.create";

    public async Task<Result<Document>> HandleAsync(CreateDocumentRequest input, CancellationToken token = default)
    {
        var document = await documentRepository.GetByTitleAsync(input.Title ?? string.Empty, token);
        if (document is not null)
        {
            return Result.Fail(new AlreadyExistError(ressource, document.Id.ToString()));
        }

        var resultDocument = documentService.CreateDocument(input);
        if (resultDocument.IsFailed)
        {
            return Result.Fail(resultDocument.Errors);
        }

        document = resultDocument.Value;
        document.AddDomainEvent(new CreateDocumentEvent
        {
            Title = document.Title,
            MimeType = document.Metadata.MimeType,
            Key = documentService.CreateKeyStorage(input.FileName),
        });
        try
        {
            await unitOfWork.ExecuteAsync(async () =>
            {
                await documentRepository.SaveAsync(document, token);
            });
        }
        catch
        {
            throw;
        }

        return document!;
    }
}