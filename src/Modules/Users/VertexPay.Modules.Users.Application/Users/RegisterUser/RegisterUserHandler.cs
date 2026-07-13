using VertexPay.Common.Domain;
using VertexPay.Modules.Users.Application.Abstractions.Data;
using VertexPay.Modules.Users.Application.Abstractions.Identity;
using VertexPay.Modules.Users.Domain.Repositories;
using VertexPay.Modules.Users.Domain.Users.Entities;
using VertexPay.Modules.Users.Domain.Users.ValueObjects;

namespace VertexPay.Modules.Users.Application.Users.RegisterUser;

public sealed class RegisterUserHandler(
    IIdentityProviderService identityProviderService, 
    IUserRepository userRepository, 
    IUnitOfWork unitOfWork)
{
    public async Task<Result<Guid>> Handle(RegisterUser request, CancellationToken cancellationToken)
    {
        Result<string> registrationResult = await identityProviderService.RegisterUserAsync(
            new UserModel(request.Email, request.Password, request.FirstName, request.LastName), cancellationToken);

        if (registrationResult.IsFailure)
        {
            return Result.Failure<Guid>(registrationResult.Error);
        }

        EmailAddress email = EmailAddress.Create(request.Email).Value;

        Result<User> userResult = User.Create(
            email: email, 
            phoneNumber: null, 
            address: null,
            fullName: null,
            identityId: registrationResult.Value);

        if (userResult.IsFailure)
        {
            return Result.Failure<Guid>(userResult.Error);
        }

        userRepository.Insert(userResult.Value);

        int rows = await unitOfWork.SaveChangesAsync(cancellationToken);
        Console.WriteLine(rows);
        return userResult.Value.Id;
    }
}
