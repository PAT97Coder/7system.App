using _7system.Application.Interfaces;
using _7system.Domain.Entities;
using _7system.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace _7system.Infrastructure.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _context;

    public AuthRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DmUser?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _context.DmUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }
}