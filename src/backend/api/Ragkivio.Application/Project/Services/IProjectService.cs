namespace Ragkivio.Application.Project.Services;

using Ragkivio.Domain.Project;
using Ragkivio.Domain.Document;
using FluentResults;

public interface IProjectService 
{
    IQueryable<Project> GetAll();
    Task<bool> ProjectAlreadyExistAsync(string name, CancellationToken token);
    Task<bool> ProjectAlreadyExistAsync(Guid id, CancellationToken token);
    Task<Result<Project>> AddDocumentInProject(Guid projectId, Document document, CancellationToken token);
}