namespace Ragkivio.Domain.Document;

using System.Diagnostics.CodeAnalysis;
using Ragkivio.Domain.Common;

public class Document : Entity, IDisposable
{
    public string Title { get; set; } = string.Empty;
    public Stream Content { get; set; } = null!;
    public DocumentMetadata Metadata { get; set; } = null!;
    public DocumentStatus Status { get; set; } = DocumentStatus.None;

    public void Dispose()
    {
        Content?.Dispose();
    }
}

public sealed class DocumentComparer : EqualityComparer<Document>
{
    public override bool Equals(Document? x, Document? y)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);

        return x.Id == y.Id 
            && x.Metadata?.CheckSum == y.Metadata?.CheckSum;
    }

    public override int GetHashCode([DisallowNull] Document obj)
    {
        throw new NotImplementedException();
    }
}