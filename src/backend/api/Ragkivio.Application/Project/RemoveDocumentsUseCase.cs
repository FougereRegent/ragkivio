namespace Ragkivio.Application.Project;

using FluentResults;
using Ragkivio.Application.Common;
using Ragkivio.Application.Project.Dto;
using Ragkivio.Domain.Project;

public sealed class RemoveDocumentUseCase(IProjectRepository projectRepository, IUnitOfWork unitOfWork) : IUseCaseAsync<List<Project>, List<RemoveDocumentRequest>>
{
    public async Task<Result<List<Project>>> HandleAsync(List<RemoveDocumentRequest> input, CancellationToken token = default)
    {
        if (input.Count > 50)
        {
            return Result.Fail("too long");
        }

        var projects = await LoadingAllProjectAsync(input.Select(pre => pre.ProjectId).ToArray(), token);
        var documentToRemove = input.ToDictionary(pre => pre.ProjectId, pre => pre.DocumentIds.ToHashSet());

        foreach (var project in projects)
        {
            if (!documentToRemove.TryGetValue(project.Id, out var documents)) continue;

            project.Documents.RemoveAll(pre => documents.Contains(pre.Id));
        }

        try
        {
            await unitOfWork.ExecuteAsync(async () =>
            {
                await projectRepository.UpdateAsync(projects, token);
            }, token);
        }
        catch
        {
            throw;
        }

        return projects;
    }

    private async Task<List<Project>> LoadingAllProjectAsync(Guid[] guids, CancellationToken token)
    {
        return await projectRepository.GetByIdsAsync(guids, token);
    }
}