namespace Ragkivio.Application.Document.Services;

using FluentResults;
using Ragkivio.Application.Document.Dto;
using Ragkivio.Domain.Document;

public interface IDocumentService
{
    public IQueryable<Document> GetAll();
    public Result<Document> CreateDocument(CreateDocumentRequest requestDocument);
    public Task<Result<Document>> GetDocumentByIdAsync(Guid documentId, CancellationToken token);
    public Task<Result<Document>> GetDocumentByChekcSumAsync(Stream document, CancellationToken token);

    public string CreateKeyStorage(string filename);
}