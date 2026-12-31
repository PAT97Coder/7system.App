using _7system.Application.Common.Exceptions;
using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using _7system.Application.Services;
using _7system.Domain.Entities;

namespace _7system.UnitTests;

public sealed class GroupServiceTests
{
    [Fact]
    public async Task CreateAsync_RejectsWhitespaceOnlyDisplayName()
    {
        var service = new GroupService(new FakeGroupRepository());

        await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(
            new CreateGroupRequest { DisplayName = "  " }));
    }

    [Fact]
    public async Task CreateAsync_RejectsUnknownDepartment()
    {
        var service = new GroupService(new FakeGroupRepository { DepartmentExists = false });

        await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(
            new CreateGroupRequest { DisplayName = "Admins", IdDept = "NOPE" }));
    }

    [Fact]
    public async Task GetAllAsync_NormalizesPagination()
    {
        var repository = new FakeGroupRepository
        {
            PagedResult = new PagedResult<DmGroup>
            {
                PageIndex = 1,
                PageSize = 100
            }
        };

        var result = await new GroupService(repository).GetAllAsync(
            null,
            null,
            new PaginationRequest { Page = 0, PageSize = 500 });

        Assert.Equal(1, repository.LastPagination!.Page);
        Assert.Equal(100, repository.LastPagination.PageSize);
        Assert.Equal(1, result.PageIndex);
    }

    [Fact]
    public async Task DeleteAsync_RejectsGroupWithMembers()
    {
        var repository = new FakeGroupRepository
        {
            Group = new DmGroup { Id = 1, DisplayName = "Admins" },
            HasUsers = true
        };

        await Assert.ThrowsAsync<ConflictException>(() =>
            new GroupService(repository).DeleteAsync(1));
    }

    private sealed class FakeGroupRepository : IGroupRepository
    {
        public DmGroup? Group { get; set; }
        public bool DepartmentExists { get; set; } = true;
        public bool HasUsers { get; set; }
        public PagedResult<DmGroup> PagedResult { get; set; } = new();
        public PaginationRequest? LastPagination { get; private set; }

        public Task<PagedResult<DmGroup>> GetAllAsync(
            string? idDept,
            string? search,
            PaginationRequest pagination,
            CancellationToken cancellationToken = default)
        {
            LastPagination = pagination;
            return Task.FromResult(PagedResult);
        }

        public Task<DmGroup?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(Group);

        public Task<DmGroup?> GetTrackedByIdAsync(
            int id,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(Group);

        public Task<bool> DepartmentExistsAsync(
            string idDept,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(DepartmentExists);

        public IReadOnlyDictionary<int, int> UserCounts { get; set; } = new Dictionary<int, int>();

        public Task<IReadOnlyDictionary<int, int>> GetUserCountsAsync(
            IReadOnlyCollection<int> groupIds,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(UserCounts);

        public Task<int> GetUserCountAsync(
            int groupId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(UserCounts.GetValueOrDefault(groupId));

        public Task<bool> HasUsersAsync(
            int groupId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(HasUsers);

        public Task<DmGroup> AddAsync(
            DmGroup group,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(group);

        public Task UpdateAsync(
            DmGroup group,
            CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task DeleteAsync(
            DmGroup group,
            CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}
