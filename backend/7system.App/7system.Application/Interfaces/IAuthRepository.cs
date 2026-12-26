using _7system.Domain.Entities;

namespace _7system.Application.Interfaces;

public interface IAuthRepository
{
    Task<DmUser?> GetByIdAsync(string id, CancellationToken cancellationToken = default);
}
