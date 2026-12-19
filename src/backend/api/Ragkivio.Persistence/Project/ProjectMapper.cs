using Ragkivio.Domain.Document;
using Ragkivio.Persistence.Document;

namespace Ragkivio.Persistence.Project;

using Ragkivio.Domain.Common;
using Ragkivio.Domain.Project;
using Riok.Mapperly.Abstractions;
using ProjectDomain = Ragkivio.Domain.Project.Project;
using ProjectPersistence = Ragkivio.Persistence.Project.Project;
using DocumentDomain = Ragkivio.Domain.Document.Document;
using DocumentPersistence = Ragkivio.Persistence.Document.Document;

[Mapper]
[UseStaticMapper(typeof(DocumentMapper))]
internal static partial class ProjectMapper
{
    [MapProperty(nameof(ProjectPersistence.Color), nameof(ProjectDomain.Color), Use = nameof(MapColor))]
    [MapProperty(nameof(ProjectPersistence.IsShared), nameof(ProjectDomain.Visibility), Use = nameof(MapVisibility))]
    public static partial ProjectDomain ToDomain(ProjectPersistence project);

    [MapProperty(nameof(ProjectDomain.Visibility), nameof(ProjectPersistence.IsShared), Use = nameof(MapToShared))]
    [MapProperty(nameof(ProjectDomain.Color), nameof(ProjectPersistence.Color), Use = nameof(MapColorHex))]
    public static partial ProjectPersistence ToPersistence(ProjectDomain project);

    [MapperIgnoreSource(nameof(ProjectPersistence.Documents))]
    [MapperIgnoreTarget(nameof(ProjectDomain.Documents))]
    public static partial IQueryable<ProjectDomain> ProjectToDomain(this IQueryable<ProjectPersistence> projects);


    [MapProperty(nameof(ProjectDomain.Visibility), nameof(ProjectPersistence.IsShared), Use = nameof(MapToShared))]
    [MapProperty(nameof(ProjectDomain.Color), nameof(ProjectPersistence.Color), Use = nameof(MapColorHex))]
    [MapProperty(nameof(ProjectDomain.Documents), nameof(ProjectPersistence.Documents), Use = nameof(HydrateDocumentsPersistence))]
    public static partial void Hydrate(ProjectDomain source, ProjectPersistence target);

    public static partial void Hydrate(ProjectPersistence source, ProjectDomain target);

    private static void HydrateDocumentsPersistence(List<DocumentDomain> source, List<DocumentPersistence> target)
    {
        target.RemoveAll(pre => source.All(k => k.Id != pre.Id));
        foreach (var sourceDocument in source)
        {
            var existing = target.FirstOrDefault(pre => pre.Id == sourceDocument.Id);
            if (existing is null)
            {
                var doc = new DocumentPersistence();
                DocumentMapper.Hydrate(sourceDocument, doc);
                target.Add(doc);
            }
            else
            {
                DocumentMapper.Hydrate(sourceDocument, existing);
            }
        }
    }
    
    private static void HydrateDocumentsDomain(List<DocumentPersistence> source, List<DocumentDomain> target)
    {
        target.RemoveAll(pre => source.All(k => k.Id != pre.Id));
        foreach (var sourceDocument in source)
        {
            var existing = target.FirstOrDefault(pre => pre.Id == sourceDocument.Id);
            if (existing is null)
            {
                var doc = new DocumentDomain() {Metadata = new DocumentMetadata() };
                DocumentMapper.Hydrate(sourceDocument, doc);
                target.Add(doc);
            }
            else
            {
                DocumentMapper.Hydrate(sourceDocument, existing);
            }
        }
    }

    private static ColorElement MapColor(string color)
    {
        return new ColorElement
        {
            ColorHex = color
        };
    }

    private static string MapColorHex(ColorElement color)
    {
        return color.ColorHex;
    }

    private static Visibility MapVisibility(bool isShared) {
        return isShared ? Visibility.SHARED : Visibility.PRIVATE;
    }

    private static bool MapToShared(Visibility visibility) {
        return visibility == Visibility.SHARED ? true : false;
    }
}