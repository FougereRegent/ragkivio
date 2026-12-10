namespace Ragkivio.Application.Document;

using FluentResults;
using Ragkivio.Application.Common;
using Ragkivio.Application.Document.Dto;
using Ragkivio.Domain.Document;
using Ragkivio.Application.Common.Errors;
using Ragkivio.Application.Document.Services;
using Ragkivio.Application.Project.Services;
using Ragkivio.Domain.Project;

public sealed class CreateDocumentUseCase(IDocumentRepository documentRepository,
        IDocumentService documentService,
        IFileStorageService fileStorageService,
        IProjectService projectService,
        IProjectRepository projectRepository,
        IUnitOfWork unitOfWork) : IUseCaseAsync<Document, CreateDocumentRequest>
{
    private const string ressource = "document.create";

    public async Task<Result<Document>> HandleAsync(CreateDocumentRequest input, CancellationToken token = default)
    {
        var resDocument = await documentService.GetDocumentByChekcSumAsync(input.Content, token);
        if (resDocument.IsSuccess)
        {
            return await SaveInProject(input.ProjectId, resDocument.Value, token);
        }
        else if (resDocument.IsFailed && resDocument.Errors.Count == 1 && resDocument.Errors[0] is NotFoundError)
        {
            return await CreateDocumentAsync(input, token);
        }
        else
        {
            return Result.Fail(resDocument.Errors);
        }

    }

    private async Task<Result<Document>> CreateDocumentAsync(CreateDocumentRequest input, CancellationToken token)
    {
        var resultDocument = documentService.CreateDocument(input);
        if (resultDocument.IsFailed)
        {
            return Result.Fail(resultDocument.Errors);
        }

        var document = resultDocument.Value;
        await StoreDocument(document, token);

        if (input.ProjectId == Guid.Empty)
        {
            var result = await SaveInGlobalSpace(document, token);
            document = result.Value;
        }
        else
        {
            var result = await SaveInProject(input.ProjectId, document, token);
            document = result.Value;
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

    private async Task<Result<Document>> SaveInProject(Guid projectId, Document document, CancellationToken token)
    {
        var addDocumentInProjectResult = await projectService.AddDocumentInProject(projectId, document, token);

        if (addDocumentInProjectResult.IsFailed)
        {
            return Result.Fail(addDocumentInProjectResult.Errors);
        }

        var project = addDocumentInProjectResult.Value;
        try
        {
            await unitOfWork.ExecuteAsync(async () =>
            {
                await projectRepository.UpdateAsync(project, token);
            });
        }
        catch
        {
            throw;
        }

        return project.Documents.First(pre => pre.Metadata.CheckSum == document.Metadata.CheckSum);
    }

    private async Task<Result<Document>> SaveInGlobalSpace(Document document, CancellationToken token)
    {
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

        return document;
    }
}