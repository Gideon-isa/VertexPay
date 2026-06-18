namespace VertexPay.Modules.Users.Domain;

public interface IUserRepository
{
    Task<Users.Entities.User?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    void Insert(Users.Entities.User user);
}
