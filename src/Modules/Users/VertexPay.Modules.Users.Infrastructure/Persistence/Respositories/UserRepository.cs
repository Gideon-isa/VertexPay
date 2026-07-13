using VertexPay.Modules.Users.Domain.Repositories;
using VertexPay.Modules.Users.Domain.Users.Entities;
using VertexPay.Modules.Users.Domain.Users.ValueObjects;
using VertexPay.Modules.Users.Infrastructure.Database;

namespace VertexPay.Modules.Users.Infrastructure.Persistence.Respositories;

public sealed class UserRepository(UsersDbContext context) : IUserRepository
{
    public void Insert(User user)
    {
        foreach (Role role in user.Roles)
        {
            context.Attach(role);
        }
        context.Users.Add(user);
    }
}
