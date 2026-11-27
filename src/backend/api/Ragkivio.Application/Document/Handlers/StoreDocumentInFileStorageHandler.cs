using Ragkivio.Domain.Common;
using Ragkivio.Domain.Document.DomainEvent;

namespace Ragkivio.Application.Document.Handlers;

internal sealed class StoreDocumentInFileStorageHandler : IDomainEventHandler<CreateDocumentEvent>
{
    public async Task HandleAsync(CreateDocumentEvent @event, CancellationToken cancellationToken = default)
    {
        await Task.CompletedTask;
    }
}