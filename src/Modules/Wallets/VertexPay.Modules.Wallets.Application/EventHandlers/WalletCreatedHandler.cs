using VertexPay.Common.Application.EventBus;
using VertexPay.Common.Messages.Wallets;

namespace VertexPay.Modules.Wallets.Application.EventHandlers;

/// <summary>
/// In-process reaction to a wallet being created. This is NOT how Ledger or other
/// modules learn about it — see the integration handler below for that. This is for
/// Wallet-module-internal side effects only, e.g. seeding a read-model row.
/// </summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
internal sealed class WalletCreatedHandler
{
    //private readonly IEventBus _eventBus;   // Wolverine's IMessageBus, abstracted

    //public WalletCreatedHandler(IEventBus eventBus)
    //    => _eventBus = eventBus;

    //public async Task Handle(WalletCreatedDomainEvent evt, CancellationToken ct)
    //{
    //    // Translate the rich in-process domain event into a flat, primitive-typed
    //    // integration event. This is the ONLY place that boundary crossing happens —
    //    // other modules subscribe to WalletCreated (the integration event), never
    //    // to WalletCreatedDomainEvent directly, which they can't even see (internal).
    //    await _eventBus.PublishAsync(new WalletCreated(evt.WalletId, evt.UserId, DateTimeOffset.UtcNow), ct);
    //}
}


[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
internal sealed class WalletClosedHandler
{
    //private readonly IEventBus _eventBus;

    //public WalletClosedHandler(IEventBus eventBus)
    //    => _eventBus = eventBus;

    //public async Task Handle(WalletClosedDomainEvent evt, CancellationToken ct)
    //{
    //    await _eventBus.PublishAsync(new WalletClosed(evt.WalletId, DateTimeOffset.UtcNow), ct);
    //}
}
