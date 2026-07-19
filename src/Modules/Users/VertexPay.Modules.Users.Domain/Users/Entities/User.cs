using VertexPay.Common.Domain;
using VertexPay.Common.Domain.Authorization;
using VertexPay.Modules.Users.Domain.User.Enum;
using VertexPay.Modules.Users.Domain.User.ValueObjects;
using VertexPay.Modules.Users.Domain.Users.DomainEvents;
using VertexPay.Modules.Users.Domain.Users.ValueObjects;

namespace VertexPay.Modules.Users.Domain.Users.Entities;

public sealed class User : AggregateRoot<Guid>
{
    private readonly List<Role> _roles = [];
    private User() { }

    public EmailAddress Email { get; private set; }
    public PhoneNumber? PhoneNumber { get; private set; }
    public Address? Address { get; private set; }
    public FullName? FullName { get; private set; }
    public UserStatus Status { get; private set; }
    public KycTier KycTier { get; private set; }
    public string IdentityId { get; private set; }


    public IReadOnlyCollection<Role> Roles => _roles.ToList();

    public static Result<User> Create(
        EmailAddress email,
        PhoneNumber? phoneNumber,
        Address? address,
        FullName? fullName,
        string identityId)
    {
        if (string.IsNullOrWhiteSpace(identityId))
        {
            return Result.Failure<User>(new DomainError("400", "Identity Id is required", ErrorType.Validation));
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            PhoneNumber = phoneNumber,
            Address = address,
            FullName = fullName,
            IdentityId = identityId
        };
        user._roles.Add(Role.Member);
        user.Raise(new UserRegisteredDomainEvent(user.Id));
        return user;
    }

    public void UpdateProfile(FullName fullName)
    {
        FullName = fullName;
    }

    public void Suspend()
    {
        Status = UserStatus.Suspended;
    }

    public void Activate()
    {
        Status = UserStatus.Active;
    }

    public Result UpgradeKyc(KycTier newTier)
    {
        if (newTier < KycTier)
        {
            return Result.Failure(new DomainError("409", "KYC tier cannot be downgraded.", ErrorType.Conflict));
        }

        KycTier = newTier;
        return Result.Success();
    }
}
