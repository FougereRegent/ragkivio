namespace Ragkivio.Application.Document.Dto;

public record CreateDocumentRequest(
        string Title,
        string FileName,
        Guid ProjectId,
        Stream Content
        );