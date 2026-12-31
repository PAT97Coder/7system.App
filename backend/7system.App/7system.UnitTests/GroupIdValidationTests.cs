using _7system.Application.Common.Exceptions;
using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using _7system.Application.Services;
using _7system.Domain.Entities;

namespace _7system.UnitTests;

public sealed class GroupIdValidationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GroupService_RejectsNonPositiveId(int id)
    {
        var service = new GroupService(new FakeGroupRepository());

        await Assert.ThrowsAsync<ValidationException>(() => service.GetByIdAsync(id));
        await Assert.ThrowsAsync<ValidationException>(() => service.DeleteAsync(id));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GroupUserService_RejectsNonPositiveGroupId(int groupId)
    {
        var service = new GroupUserService(new FakeGroupUserRepository());

        await Assert.ThrowsAsync<ValidationException>(() =>
            service.GetAllAsync(groupId, null, new PaginationRequest()));

        await Assert.ThrowsAsync<ValidationException>(() =>
            service.CreateAsync(groupId, new CreateGroupUserRequest { UserId = "U001" }));
    }

    private sealed class FakeGroupRepository : IGroupRepository
    {
        public Task<PagedResult<DmGroup>> GetAllAsync(
            string? idDept, string? search, PaginationRequest pagination, CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedResult<DmGroup>());

        public Task<DmGroup?> GetByIdAsync(int id, CancellationToken ct = default) => Task.FromResult<DmGroup?>(null);
        public Task<DmGroup?> GetTrackedByIdAsync(int id, CancellationToken ct = default) => Task.FromResult<DmGroup?>(null);
        public Task<bool> DepartmentExistsAsync(string idDept, CancellationToken ct = default) => Task.FromResult(true);
        public Task<IReadOnlyDictionary<int, int>> GetUserCountsAsync(IReadOnlyCollection<int> groupIds, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyDictionary<int, int>>(new Dictionary<int, int>());
        public Task<int> GetUserCountAsync(int groupId, CancellationToken ct = default) => Task.FromResult(0);
        public Task<bool> HasUsersAsync(int groupId, CancellationToken ct = default) => Task.FromResult(false);
        public Task<DmGroup> AddAsync(DmGroup group, CancellationToken ct = default) => Task.FromResult(group);
        public Task UpdateAsync(DmGroup group, CancellationToken ct = default) => Task.CompletedTask;
        public Task DeleteAsync(DmGroup group, CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class FakeGroupUserRepository : IGroupUserRepository
    {
        public Task<bool> GroupExistsAsync(int groupId, CancellationToken ct = default) => Task.FromResult(true);
        public Task<bool> UserExistsAsync(string userId, CancellationToken ct = default) => Task.FromResult(true);
        public Task<bool> MembershipExistsAsync(int groupId, string userId, int? excludeId = null, CancellationToken ct = default) => Task.FromResult(false);
        public Task<PagedResult<GroupUserDto>> GetAllAsync(
            int groupId, string? search, PaginationRequest pagination, CancellationToken ct = default) =>
            Task.FromResult(new PagedResult<GroupUserDto>());
        public Task<GroupUserDto?> GetByUserIdAsync(int groupId, string userId, CancellationToken ct = default) =>
            Task.FromResult<GroupUserDto?>(null);
        public Task<DmGroupUser> AddAsync(DmGroupUser membership, CancellationToken ct = default) => Task.FromResult(membership);
        public Task UpdateAsync(DmGroupUser membership, CancellationToken ct = default) => Task.CompletedTask;
        public Task<bool> DeleteAsync(int groupId, string userId, CancellationToken ct = default) => Task.FromResult(false);
    }
}
