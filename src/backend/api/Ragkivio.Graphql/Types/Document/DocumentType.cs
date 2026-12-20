namespace Ragkivio.Graphql.Types.Document;

using Ragkivio.Domain.Document;
using Ragkivio.Domain.Project;
using Ragkivio.Graphql.Dataloaders.Project;
using Ragkivio.Graphql.Types.Project;

public sealed class CreateDocumentInput
{
    public IFile File { get; set; } = null!;
    public Guid ProjectId { get; set; }
    public string? Name { get; set; } = string.Empty;
}

public sealed class CreateDocumentType : InputObjectType<CreateDocumentInput>
{
    protected override void Configure(IInputObjectTypeDescriptor<CreateDocumentInput> descriptor)
    {
        base.Configure(descriptor);

        descriptor.Field(f => f.File)
            .Type<UploadType>();

        descriptor.Field(f => f.ProjectId)
            .Type<UuidType>();
    }
}

public sealed class DocumentType : ObjectType<Document>
{
    protected override void Configure(IObjectTypeDescriptor<Document> descriptor)
    {
        base.Configure(descriptor);

        descriptor.Field(f => f.Id)
            .Type<UuidType>();

        descriptor.Field(f => f.Title)
            .Type<StringType>();

        descriptor.Field(f => f.Status)
            .Type<EnumType<DocumentStatus>>();

        descriptor.Field("projects")
            .ParentRequires<Document>(d => d.Id)
            .ResolveWith<DocumentResolver>(r => DocumentResolver.GetProjectsAsync(default!, default!, default))
            .Type<ListType<ProjectType>>();

        descriptor.Ignore(f => f.Content);
    }
}

public class DocumentResolver {
    public static async Task<List<Project>> GetProjectsAsync(
        [Parent] Document document,
        IProjectsByDocumentsIdsDataLoader dataloader,
        CancellationToken token)
    {
        return await dataloader.LoadAsync(document.Id, token) ?? [];
    }
}