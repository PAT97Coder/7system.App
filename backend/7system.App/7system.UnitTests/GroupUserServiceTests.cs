using _7system.Application.Common.Exceptions;
using _7system.Application.Common.Models;
using _7system.Application.DTOs;
using _7system.Application.Interfaces;
using _7system.Application.Services;
using _7system.Domain.Entities;

namespace _7system.UnitTests;

public sealed class GroupUserServiceTests
{
    [Fact]
    public async Task CreateAsync_RejectsDuplicateMembership()
    {
        var repository = new FakeGroupUserRepository
        {
            GroupExists = true,
            UserExists = true,
            Duplicate = true
        };

        await Assert.ThrowsAsync<ConflictException>(() =>
            new GroupUserService(repository).CreateAsync(1, new CreateGroupUserRequest { UserId = "U001" }));
    }

    [Fact]
    public async Task CreateAsync_RejectsMissingUser()
    {
        var repository = new FakeGroupUserRepository { GroupExists = true, UserExists = false };

        await Assert.ThrowsAsync<ValidationException>(() =>
            new GroupUserService(repository).CreateAsync(1, new CreateGroupUserRequest { UserId = "U001" }));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalseWhenMembershipDoesNotExist()
    {
        var repository = new FakeGroupUserRepository { GroupExists = true, Membership = null };

        Assert.False(await new GroupUserService(repository).DeleteAsync(1, "U001"));
    }

    private sealed class FakeGroupUserRepository : IGroupUserRepository
    {
        public bool GroupExists { get; set; }
        public bool UserExists { get; set; }
        public bool Duplicate { get; set; }
        public DmGroupUser? Membership { get; set; }

        public Task<bool> GroupExistsAsync(int groupId, CancellationToken cancellationToken = default) => Task.FromResult(GroupExists);
        public Task<bool> UserExistsAsync(string userId, CancellationToken cancellationToken = default) => Task.FromResult(UserExists);
        public Task<bool> MembershipExistsAsync(int groupId, string userId, int? excludeId = null, CancellationToken cancellationToken = default) => Task.FromResult(Duplicate);
        public Task<PagedResult<GroupUserDto>> GetAllAsync(int groupId, string? search, PaginationRequest pagination, CancellationToken cancellationToken = default) => Task.FromResult(new PagedResult<GroupUserDto>());
        public Task<GroupUserDto?> GetByUserIdAsync(int groupId, string userId, CancellationToken cancellationToken = default) => Task.FromResult<GroupUserDto?>(null);
        public Task<DmGroupUser> AddAsync(DmGroupUser membership, CancellationToken cancellationToken = default) => Task.FromResult(membership);
        public Task UpdateAsync(DmGroupUser membership, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<bool> DeleteAsync(int groupId, string userId, CancellationToken cancellationToken = default) => Task.FromResult(false);
    }
}
