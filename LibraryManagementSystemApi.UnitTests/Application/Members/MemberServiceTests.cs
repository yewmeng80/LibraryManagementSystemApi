using LibraryManagementSystemApi.Application.Members;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Repositories;
using Moq;

namespace LibraryManagementSystemApi.UnitTests.Application.Members;

public class MemberServiceTests
{
    private readonly Mock<IMemberRepository> _repository = new();
    private readonly MemberService _sut;

    public MemberServiceTests()
    {
        _sut = new MemberService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult_MappedFromRepository()
    {
        var member = new Member { Id = Guid.NewGuid(), FullName = "Jane Doe", Email = "jane@example.com", MembershipNo = "M-1" };
        var query = new MemberQueryParameters();
        _repository.Setup(r => r.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Member> { member }, 1));

        var result = await _sut.GetAllAsync(query);

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal(member.FullName, result.Items[0].FullName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Member?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsDto_WhenFound()
    {
        var member = new Member { Id = Guid.NewGuid(), FullName = "Jane Doe", Email = "jane@example.com", MembershipNo = "M-1" };
        _repository.Setup(r => r.GetByIdAsync(member.Id, It.IsAny<CancellationToken>())).ReturnsAsync(member);

        var result = await _sut.GetByIdAsync(member.Id);

        Assert.NotNull(result);
        Assert.Equal(member.FullName, result!.FullName);
    }

    [Fact]
    public async Task CreateAsync_ThrowsArgumentException_WhenMembershipNoEmpty()
    {
        var dto = new CreateMemberDto("Jane Doe", "jane@example.com", "");

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(dto));

        _repository.Verify(r => r.AddAsync(It.IsAny<Member>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CreatesMemberAndReturnsDto_WhenValid()
    {
        var dto = new CreateMemberDto("Jane Doe", "jane@example.com", "M-1");

        var result = await _sut.CreateAsync(dto);

        Assert.Equal(dto.FullName, result.FullName);
        Assert.Equal(dto.Email, result.Email);
        Assert.Equal(dto.MembershipNo, result.MembershipNo);
        _repository.Verify(r => r.AddAsync(It.Is<Member>(m => m.MembershipNo == dto.MembershipNo), It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Member?)null);

        var result = await _sut.UpdateAsync(Guid.NewGuid(), new UpdateMemberDto("N", "e@e.com", "M-2"));

        Assert.False(result);
        _repository.Verify(r => r.Update(It.IsAny<Member>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesFieldsAndReturnsTrue_WhenFound()
    {
        var member = new Member { Id = Guid.NewGuid(), FullName = "Old", Email = "old@example.com", MembershipNo = "Old" };
        _repository.Setup(r => r.GetByIdAsync(member.Id, It.IsAny<CancellationToken>())).ReturnsAsync(member);
        _repository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var dto = new UpdateMemberDto("New", "new@example.com", "New");

        var result = await _sut.UpdateAsync(member.Id, dto);

        Assert.True(result);
        Assert.Equal("New", member.FullName);
        Assert.Equal("new@example.com", member.Email);
        Assert.Equal("New", member.MembershipNo);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Member?)null);

        var result = await _sut.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
        _repository.Verify(r => r.Remove(It.IsAny<Member>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_RemovesAndReturnsTrue_WhenFound()
    {
        var member = new Member { Id = Guid.NewGuid(), FullName = "N", Email = "e@e.com", MembershipNo = "M" };
        _repository.Setup(r => r.GetByIdAsync(member.Id, It.IsAny<CancellationToken>())).ReturnsAsync(member);
        _repository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.DeleteAsync(member.Id);

        Assert.True(result);
        _repository.Verify(r => r.Remove(member), Times.Once);
    }
}
