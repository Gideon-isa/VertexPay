using System.Runtime.ConstrainedExecution;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Common.Presentation.ApiResult;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Users.Application.Users.GetUser;
using Wolverine;
using static VertexPay.Modules.Users.Presentation.Users.RegisterUser;

namespace VertexPay.Modules.Users.Presentation.Users;

internal sealed class GetUser : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("users/{id:Guid}", async (Guid id, IMessageBus bus) =>
        {
            Result<UserResponse> result = await bus.InvokeAsync<Result<UserResponse>>(new GetUserQuery(id));

            return result.Match(Results.Ok, ApiResults.Problem);
        })
         .RequireAuthorization(Permission.ReadOwnProfile.Code)
         .WithTags(Tags.Users)
         .WithName("GetUser")
         .WithSummary("Get User user")
         .WithDescription("Retrieves a user");
    }
}

