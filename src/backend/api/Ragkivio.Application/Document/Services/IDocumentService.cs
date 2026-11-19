namespace Ragkivio.Application.Document.Services;

using FluentResults;
using Ragkivio.Application.Document.Dto;
using Ragkivio.Domain.Document;

public interface IDocumentService
{
    public Result<Document> CreateDocument(CreateDocumentRequest requestDocument);
    public string CreateKeyStorage(string filename);
}