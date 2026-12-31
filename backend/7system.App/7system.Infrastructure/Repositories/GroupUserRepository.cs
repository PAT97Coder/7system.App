using _7system.Application.Common.Exceptions;
using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using _7system.Domain.Entities;
using _7system.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace _7system.Infrastructure.Repositories;

public sealed class GroupUserRepository(
    AppDbContext context,
    ILogger<GroupUserRepository> logger) : IGroupUserRepository
{
    public Task<bool> GroupExistsAsync(int groupId, CancellationToken cancellationToken = default) =>
        context.DmGroups.AnyAsync(group => group.Id == groupId, cancellationToken);

    public Task<bool> UserExistsAsync(string userId, CancellationToken cancellationToken = default) =>
        context.DmUsers.AnyAsync(user => user.Id == userId, cancellationToken);

    public Task<bool> MembershipExistsAsync(int groupId, string userId, int? excludeId = null, CancellationToken cancellationToken = default) =>
        context.DmGroupUsers.AnyAsync(membership =>
            membership.IdGroup == groupId
            && membership.IdUser == userId
            && (!excludeId.HasValue || membership.Id != excludeId.Value), cancellationToken);

    public async Task<PagedResult<GroupUserDto>> GetAllAsync(int groupId, string? search, PaginationRequest pagination, CancellationToken cancellationToken = default)
    {
        pagination = pagination.Normalize();
        var query = from membership in context.DmGroupUsers.AsNoTracking()
                    join user in context.DmUsers.AsNoTracking() on membership.IdUser equals user.Id
                    where membership.IdGroup == groupId
                    select new
                    {
                        MembershipId = membership.Id,
                        GroupId = membership.IdGroup,
                        UserId = membership.IdUser,
                        UserDisplayName = user.DisplayName,
                        UserDisplayNameVn = user.DisplayNameVn
                    };

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(item => item.UserId.Contains(term)
                || (item.UserDisplayName != null && item.UserDisplayName.Contains(term))
                || (item.UserDisplayNameVn != null && item.UserDisplayNameVn.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(item => item.UserId)
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(item => new GroupUserDto(
                item.MembershipId,
                item.GroupId,
                item.UserId,
                item.UserDisplayName,
                item.UserDisplayNameVn))
            .ToListAsync(cancellationToken);

        return new PagedResult<GroupUserDto>
        {
            Items = items,
            PageIndex = pagination.Page,
            PageSize = pagination.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pagination.PageSize)
        };
    }

    public Task<GroupUserDto?> GetByUserIdAsync(int groupId, string userId, CancellationToken cancellationToken = default) =>
        (from membership in context.DmGroupUsers.AsNoTracking()
         join user in context.DmUsers.AsNoTracking() on membership.IdUser equals user.Id
         where membership.IdGroup == groupId && membership.IdUser == userId
         select new GroupUserDto(membership.Id, membership.IdGroup, membership.IdUser, user.DisplayName, user.DisplayNameVn))
        .FirstOrDefaultAsync(cancellationToken);

    public async Task<DmGroupUser> AddAsync(DmGroupUser membership, CancellationToken cancellationToken = default)
    {
        try
        {
            context.DmGroupUsers.Add(membership);
            await context.SaveChangesAsync(cancellationToken);
            return membership;
        }
        catch (DbUpdateException exception) when (DuplicateKeyDetector.IsDuplicateKey(exception))
        {
            LogDuplicateKey(exception, "add", membership.IdGroup, membership.IdUser);
            throw new ConflictException("User đã thuộc nhóm.");
        }
    }

    public async Task UpdateAsync(DmGroupUser membership, CancellationToken cancellationToken = default)
    {
        try
        {
            context.DmGroupUsers.Update(membership);
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (DuplicateKeyDetector.IsDuplicateKey(exception))
        {
            LogDuplicateKey(exception, "update", membership.IdGroup, membership.IdUser);
            throw new ConflictException("User đã thuộc nhóm.");
        }
    }

    private void LogDuplicateKey(Exception exception, string operation, int groupId, string userId) =>
        logger.LogWarning(
            exception,
            "Duplicate group membership detected on {Operation}: group {GroupId}, user {UserId} (SQL error {SqlErrorNumber})",
            operation,
            groupId,
            userId,
            DuplicateKeyDetector.GetSqlErrorNumber(exception));

    public async Task<bool> DeleteAsync(int groupId, string userId, CancellationToken cancellationToken = default)
    {
        var membership = await context.DmGroupUsers.FirstOrDefaultAsync(item => item.IdGroup == groupId && item.IdUser == userId, cancellationToken);
        if (membership is null)
            return false;
        context.DmGroupUsers.Remove(membership);
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
