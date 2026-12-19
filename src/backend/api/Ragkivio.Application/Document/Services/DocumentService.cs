namespace Ragkivio.Application.Document.Services;

using FluentResults;
using Ragkivio.Application.Document.Dto;
using Ragkivio.Domain.Document;
using System.Security.Cryptography;
using MimeDetective;
using Ragkivio.Application.User.Services;
using Ragkivio.Application.Common.Errors;

internal sealed class DocumentService : IDocumentService
{
    private readonly IContentInspector _inspector;
    private readonly IUserProvider _userProvider;
    private readonly IDocumentRepository _documentRepository;
    private readonly IFileStorageService _fileStorageService;

    private const string documentChecksumRessource = "document.get.checksum";

    public DocumentService(IUserProvider userProvider, IDocumentRepository documentRepository, IFileStorageService fileStorageService)
    {
        _inspector = new ContentInspectorBuilder()
        {
            Definitions = MimeDetective.Definitions.DefaultDefinitions.All()
        }.Build();
        _userProvider = userProvider;
        _documentRepository = documentRepository;
        _fileStorageService = fileStorageService;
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

    public async Task<Result<Document>> GetDocumentByIdAsync(Guid documentId, CancellationToken token)
    {
        if (documentId == Guid.Empty)
        {
            return Result.Fail(new NotFoundError("document.get", $"{documentId}"));
        }

        var document = await _documentRepository.GetByIdAsync(documentId, token);
        if (document is null)
        {
            return Result.Fail(new NotFoundError("document.get", $"{documentId}"));
        }

#pragma warning disable CS8600
#pragma warning disable CS8602
        token.UnsafeRegister((doc, _) => ((Document)doc).Dispose(), document);
#pragma warning restore CS8600
#pragma warning restore CS8602

        var key = CreateKeyStorage(document.Metadata.FileName);

        Stream stream = null!;
        try
        {
            stream = await _fileStorageService.GetFileAsync(new FileReferenceKey
            {
                Key = key
            }, token);
        }
        catch
        {
            throw;
        }

        document.Content = stream;
        return Result.Ok(document);
    }

    public string CreateKeyStorage(string fileName)
    {
        return $"{_userProvider.UserId}/{fileName}";
    }

    public async Task<Result<Document>> GetDocumentByChekcSumAsync(Stream document, CancellationToken token)
    {
        var checkSum = GetChecksum(document);
        var doc = await _documentRepository.GetByCheckSumAsync(checkSum, token);
        if (doc == null)
        {
            return Result.Fail(new NotFoundError(documentChecksumRessource, checkSum));
        }

        return doc;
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

    public IQueryable<Document> GetAll() =>
        _documentRepository.GetAll();
}