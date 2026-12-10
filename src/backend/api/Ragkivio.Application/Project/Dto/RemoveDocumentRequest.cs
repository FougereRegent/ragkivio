namespace Ragkivio.Application.Project.Dto;

public record RemoveDocumentRequest(
        Guid ProjectId,
        List<Guid> DocumentIds
);