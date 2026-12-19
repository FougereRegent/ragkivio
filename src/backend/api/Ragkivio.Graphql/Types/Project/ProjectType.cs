using HotChocolate.Resolvers;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Ragkivio.Application.User.Services;
using Ragkivio.Graphql.Middleware;

namespace Ragkivio.Graphql.Types.Project;

using GreenDonut.Data;
using HotChocolate.Types.Pagination;
using Ragkivio.Application.Project.Dto;
using Ragkivio.Domain.Project;
using Ragkivio.Graphql.Dataloaders.Document;
using Ragkivio.Graphql.Types.Document;
using Doc = Ragkivio.Domain.Document.Document;

public sealed class ProjectType : ObjectType<Project>
{
    protected override void Configure(IObjectTypeDescriptor<Project> descriptor)
    {
        base.Configure(descriptor);

        descriptor.Field(f => f.Name)
            .Type<NonNullType<StringType>>();

        descriptor.Field(f => f.Description)
            .Type<StringType>();

        descriptor.Field(f => f.Visibility)
            .Type<EnumType<Visibility>>();

        descriptor.Field("color")
            .Resolve(ctx =>
            {
                var parent = ctx.Parent<Project>();
                return parent.Color?.ColorHex ?? string.Empty;
            }).Type<StringType>();

        descriptor.Field("documents")
            .ParentRequires<Project>(p => p.Id)
            .UsePaging<DocumentType>(options: GraphqlOptions.DefaultPaggingOptions)
            .ResolveWith<ProjectResolver>(r => ProjectResolver.GetDocumentsAsync(default!, default!, default, default));
    }

}

public class ProjectResolver
{

    public static async Task<Connection<Doc>> GetDocumentsAsync(
         [Parent] Project project,
         IDocumentByProjectIdsDataLoader dataloader,
         PagingArguments pagingArguments,
         CancellationToken token)
    {
        var page = await dataloader
            .With(pagingArguments)
            .LoadAsync(project.Id, token);
        return page!.ToConnection();
    }
}

public sealed class CreateProjectRequestType : InputObjectType<CreateProjectRequest>
{
    protected override void Configure(IInputObjectTypeDescriptor<CreateProjectRequest> descriptor)
    {
        descriptor.Field(f => f.Name)
            .Type<NonNullType<StringType>>();
        descriptor.Field(f => f.Description)
            .Type<StringType>();
        descriptor.Field(f => f.Color)
            .Type<NonNullType<StringType>>();
        descriptor.Field(f => f.Visibility)
            .Type<EnumType<Visibility>>();
    }
}

public sealed class UpdateProjectRequestType : InputObjectType<UpdateProjectRequest>
{
    protected override void Configure(IInputObjectTypeDescriptor<UpdateProjectRequest> descriptor)
    {
        descriptor.Field(f => f.Id)
            .Type<NonNullType<UuidType>>();
        descriptor.Field(f => f.Name)
            .Type<NonNullType<StringType>>();
        descriptor.Field(f => f.Description)
            .Type<StringType>();
        descriptor.Field(f => f.Color)
            .Type<StringType>();
        descriptor.Field(f => f.Visibility)
            .Type<EnumType<Visibility>>();
    }
}

public sealed class RemoveDocumentRequestType : InputObjectType<RemoveDocumentRequest>
{
    protected override void Configure(IInputObjectTypeDescriptor<RemoveDocumentRequest> descriptor)
    {
        descriptor.Field(f => f.ProjectId)
            .Type<NonNullType<UuidType>>();
        descriptor.Field(f => f.DocumentIds)
            .Type<ListType<UuidType>>();
    }
}