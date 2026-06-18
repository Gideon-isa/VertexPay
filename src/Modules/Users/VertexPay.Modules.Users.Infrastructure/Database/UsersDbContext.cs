using Microsoft.EntityFrameworkCore;
using VertexPay.Modules.Users.Application.Abstractions.Data;
using VertexPay.Modules.Users.Domain.Users.Entities;
using VertexPay.Modules.Users.Infrastructure.Users;

namespace VertexPay.Modules.Users.Infrastructure.Database;

public sealed class UsersDbContext(DbContextOptions<UsersDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Users);
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new RoleConfiguration());
        modelBuilder.ApplyConfiguration(new PersmissionConfiguration());
    }
    
}
