using _7system.Application.Common.Models;
using _7system.Application.Interfaces;
using _7system.Domain.Entities;
using _7system.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace _7system.Infrastructure.Repositories;

public sealed class GroupRepository(AppDbContext context) : IGroupRepository
{
    public async Task<PagedResult<DmGroup>> GetAllAsync(
        string? idDept,
        string? search,
        PaginationRequest pagination,
        CancellationToken cancellationToken = default)
    {
        var query = context.DmGroups
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(idDept))
        {
            var departmentId = idDept.Trim();
            query = query.Where(group => group.IdDept == departmentId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(group =>
                group.DisplayName.Contains(term)
                || (group.DisplayNameVn != null && group.DisplayNameVn.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(group => group.Prioritize)
            .ThenBy(group => group.Id)
            .Skip((int)Math.Min(pagination.Skip(), int.MaxValue))
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<DmGroup>
        {
            Items = items,
            PageIndex = pagination.Page,
            PageSize = pagination.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pagination.PageSize)
        };
    }

    public Task<DmGroup?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default) =>
        context.DmGroups
            .AsNoTracking()
            .FirstOrDefaultAsync(
                group => group.Id == id,
                cancellationToken);

    public Task<DmGroup?> GetTrackedByIdAsync(
        int id,
        CancellationToken cancellationToken = default) =>
        context.DmGroups.FirstOrDefaultAsync(
            group => group.Id == id,
            cancellationToken);

    public Task<bool> DepartmentExistsAsync(
        string idDept,
        CancellationToken cancellationToken = default) =>
        context.DmDepartments.AnyAsync(
            department => department.Id == idDept,
            cancellationToken);

    public async Task<IReadOnlyDictionary<int, int>> GetUserCountsAsync(
        IReadOnlyCollection<int> groupIds,
        CancellationToken cancellationToken = default)
    {
        if (groupIds.Count == 0)
            return new Dictionary<int, int>();

        return await context.DmGroupUsers
            .AsNoTracking()
            .Where(groupUser => groupIds.Contains(groupUser.IdGroup))
            .GroupBy(groupUser => groupUser.IdGroup)
            .Select(groupUsers => new
            {
                GroupId = groupUsers.Key,
                UserCount = groupUsers.Count()
            })
            .ToDictionaryAsync(
                item => item.GroupId,
                item => item.UserCount,
                cancellationToken);
    }

    public Task<int> GetUserCountAsync(
        int groupId,
        CancellationToken cancellationToken = default) =>
        context.DmGroupUsers.CountAsync(
            groupUser => groupUser.IdGroup == groupId,
            cancellationToken);

    public Task<bool> HasUsersAsync(
        int groupId,
        CancellationToken cancellationToken = default) =>
        context.DmGroupUsers.AnyAsync(
            groupUser => groupUser.IdGroup == groupId,
            cancellationToken);

    public async Task<DmGroup> AddAsync(
        DmGroup group,
        CancellationToken cancellationToken = default)
    {
        context.DmGroups.Add(group);
        await context.SaveChangesAsync(cancellationToken);
        return group;
    }

    public async Task UpdateAsync(
        DmGroup group,
        CancellationToken cancellationToken = default)
    {
        context.DmGroups.Update(group);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        DmGroup group,
        CancellationToken cancellationToken = default)
    {
        context.DmGroups.Remove(group);
        await context.SaveChangesAsync(cancellationToken);
    }
}
