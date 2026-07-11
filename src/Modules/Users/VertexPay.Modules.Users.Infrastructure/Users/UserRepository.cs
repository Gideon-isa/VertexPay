using Microsoft.EntityFrameworkCore;
using VertexPay.Modules.Users.Domain;
using VertexPay.Modules.Users.Domain.Users.Entities;
using VertexPay.Modules.Users.Domain.Users.ValueObjects;
using VertexPay.Modules.Users.Infrastructure.Database;

namespace VertexPay.Modules.Users.Infrastructure.Users;

public sealed class UserRepository(UsersDbContext context) : IUserRepository
{
    public async Task<User?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Users.SingleOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public void Insert(User user)
    {
        foreach (Role role in user.Roles)
        {
            context.Attach(role);
        }
        context.Users.Add(user);
    }
}
