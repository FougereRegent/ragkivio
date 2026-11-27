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
        IFileStorageService fileStorageService,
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
        await StoreDocument(document, token);

        try
        {
            await unitOfWork.ExecuteAsync(async () =>
            {
                document = await documentRepository.SaveAsync(document, token);
            });
        }
        catch
        {
            throw;
        }

        return document!;
    }


    private async Task StoreDocument(Document document, CancellationToken token)
    {
        var key = documentService.CreateKeyStorage(document.Metadata.FileName);
        await fileStorageService.SaveFileAsync(new FileInputReferenceKey(
                    Key: key,
                    Content: document.Content,
                    MimeType: document.Metadata.MimeType
                    ),
                token);
    }
}