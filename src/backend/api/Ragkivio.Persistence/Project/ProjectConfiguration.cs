
namespace Ragkivio.Persistence.Project;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ragkivio.Persistence.Document;

internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.ToTable("projects");
        builder.HasKey(pre => pre.Id)
            .HasName("pk_projects");

        builder.Property(pre => pre.Name)
            .HasColumnName("name")
            .HasMaxLength(Project.NameSizeMax)
            .IsRequired(true);

        builder.Property(pre => pre.Description)
            .HasColumnName("description")
            .HasMaxLength(Project.DescriptionMaxSize);

        builder.Property(pre => pre.Color)
            .HasColumnName("color");

        builder.Property(pre => pre.IsShared)
            .HasColumnName("is_shared")
            .HasDefaultValue(false);

        builder.HasMany(pre => pre.Documents)
            .WithMany(doc => doc.Projects)
            .UsingEntity<Dictionary<string, object>>(
                "ProjectsDocuments",
                j => j.HasOne<Document>()
                    .WithMany()
                    .HasForeignKey("DocumentId"),

                j => j.HasOne<Project>()
                    .WithMany()
                    .HasForeignKey("ProjectId"),

                j =>
                {
                    j.ToTable("projects_documents");

                    j.IndexerProperty<Guid>("ProjectId")
                        .HasColumnName("project_id");

                    j.IndexerProperty<Guid>("DocumentId")
                        .HasColumnName("document_id");

                    j.HasKey("ProjectId", "DocumentId");
                });


        builder.HasIndex(pre => new
        {
            pre.Name,
            pre.TenantId,
            pre.IsDelete,
            pre.CreatedAt
        })
            .IsUnique();
    }
}