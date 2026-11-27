namespace Ragkivio.Application.Project.Services;

using FluentResults;
using Ragkivio.Application.Common.Errors;
using Ragkivio.Domain.Document;
using Ragkivio.Domain.Project;

internal sealed class ProjectService(IProjectRepository projectRepository) : IProjectService
{
    private const string ressourceGetProject = "project.get";

    public async Task<Result<Project>> AddDocumentInProject(Guid projectId, Document document, CancellationToken token)
    {
        var project = await projectRepository.GetByIdAsync(projectId, token);
        if(project is null) {
            return Result.Fail(new NotFoundError(ressourceGetProject, projectId.ToString()));
        }

        project.AddDocuments(document);
        return Result.Ok(project);
    }

    public IQueryable<Domain.Project.Project> GetAll() 
        => projectRepository.GetAll();


    public async Task<bool> ProjectAlreadyExistAsync(string name, CancellationToken token) {
        var project = await projectRepository.GetByNameAsync(name, token);
        return project != null;
    }

    public async Task<bool> ProjectAlreadyExistAsync(Guid id, CancellationToken token)
    {
        var project = await projectRepository.GetByIdAsync(id, token);
        return project != null;
    }
}