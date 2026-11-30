namespace Ragkivio.Application.Document.Services;

using FluentResults;
using Ragkivio.Application.Document.Dto;
using Ragkivio.Domain.Document;
using System.Security.Cryptography;
using System.Text;
using MimeDetective;
using Ragkivio.Application.User.Services;

internal sealed class DocumentService : IDocumentService
{

    private readonly IContentInspector _inspector;
    private readonly IUserProvider _userProvider;

    public DocumentService(IUserProvider userProvider)
    {
        _inspector = new ContentInspectorBuilder()
        {
            Definitions = MimeDetective.Definitions.DefaultDefinitions.All()
        }.Build();
        _userProvider = userProvider;
    }

    public Result<Document> CreateDocument(CreateDocumentRequest requestDocument)
    {
        var stream = requestDocument.Content;
        var mimeType = GetMimeType(stream);

        if (string.IsNullOrEmpty(mimeType)) return Result.Fail("");

        var fileName = requestDocument.FileName;
        var document = new Document
        {
            Title = requestDocument.Title,
            Status = DocumentStatus.None,
            Content = stream,
            Metadata = new DocumentMetadata
            {
                Size = GetTotalLentgth(stream),
                FileName = fileName,
                CheckSum = GetChecksum(stream),
                MimeType = mimeType,
                FileExtension = FileExtension(fileName),
            }
        };

        return document;
    }

    public string CreateKeyStorage(string fileName) {
        return $"{_userProvider.UserId}/{fileName}";
    }

    private long GetTotalLentgth(Stream content)
    {
        return content.Length;
    }

    private string? GetMimeType(Stream content)
    {
        content.Seek(0, SeekOrigin.Begin);
        var result = _inspector.Inspect(content);
        var mimes = result.ByMimeType()
            .Select(pre => pre.MimeType);
        content.Seek(0, SeekOrigin.Begin);
        return mimes.FirstOrDefault();
    }

    private string GetChecksum(Stream content)
    {
        content.Seek(0, SeekOrigin.Begin);
        using var sha256 = SHA256.Create();
        byte[] byteResult = sha256.ComputeHash(content);
        content.Seek(0, SeekOrigin.Begin);
        return Convert.ToHexStringLower(byteResult);
    }

    private string FileExtension(string fileName)
    {
        var lastIndex = fileName.LastIndexOf('.');
        if (lastIndex < 0)
        {
            return string.Empty; // We cannot block creation file if extention was not found
        }
        return fileName.Substring(lastIndex + 1);
    }
}