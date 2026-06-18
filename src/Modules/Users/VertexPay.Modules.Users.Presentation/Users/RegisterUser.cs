using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using VertexPay.Common.Domain;
using VertexPay.Common.Presentation.ApiResult;
using VertexPay.Common.Presentation.Endpoints;
using VertexPay.Modules.Users.Application.Users.RegisterUser;
using Wolverine;

namespace VertexPay.Modules.Users.Presentation.Users;

internal sealed class RegisterUser : IEndpoint
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S125:Sections of code should not be commented out", Justification = "<Pending>")]
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/register", async (RegisterUserRequest request, IMessageBus bus) =>
        {
           Result<Guid> result = await bus.InvokeAsync<Result<Guid>>(new Application.Users.RegisterUser.RegisterUser(
                request.Email,
                request.Password,
                request.FirstName,
                request.LastName));

            return result.Match(Results.Ok, ApiResults.Problem);
        })
         .AllowAnonymous()
         .WithTags(Tags.Users)
         .WithName("RegisterUser")
         .WithSummary("Register a new user")
         .WithDescription("Creates a new user account");
        
    }

    internal sealed class RegisterUserRequest
    {
        public string Email { get; init; }

        public string Password { get; init; }

        public string FirstName { get; init; }

        public string LastName { get; init; }
    }
}
