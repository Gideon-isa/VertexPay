using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using VertexPay.Common.Presentation.Endpoints;
using Wolverine;

namespace VertexPay.Modules.Wallets.Presentation.CloseWallet;

internal sealed class CloseWallet : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("wallets/{walletId:guid}/close", async (CloseWalletRequest request, IMessageBus bus) =>
        {

        })
        .AllowAnonymous()
        .WithTags(Tags.Wallet)
        .WithName("CloseWaller")
        .WithSummary("Close a wallet")
        .WithDescription("Closes a user wallet");
    }

    internal sealed class CloseWalletRequest
    {

    }
}
