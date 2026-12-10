namespace Ragkivio.Application.Configuration.Project;

using Microsoft.Extensions.DependencyInjection;
using Ragkivio.Application.Project;
using Ragkivio.Application.Project.Services;

public static class ProjectConfiguration
{
    extension(IServiceCollection serviceColelction)
    {
        public IServiceCollection AddProject()
        {
            serviceColelction.AddScoped<IProjectService, ProjectService>()
                .AddTransient<CreateProjectUseCase>()
                .AddTransient<DeleteProjectUseCase>()
                .AddTransient<UpdateProjectUseCase>()
                .AddTransient<RemoveDocumentUseCase>();

            return serviceColelction;
        }
    }
}