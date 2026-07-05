using LibraryManagementSystemApi.Application.Users;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Domain.Enums;
using LibraryManagementSystemApi.Infrastructure.Repositories;
using Moq;

namespace LibraryManagementSystemApi.UnitTests.Application.Users;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _sut = new UserService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult_MappedFromRepository()
    {
        var user = new User { Id = Guid.NewGuid(), Username = "jdoe", Email = "jdoe@example.com", Role = UserRole.Librarian };
        var query = new UserQueryParameters();
        _repository.Setup(r => r.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<User> { user }, 1));

        var result = await _sut.GetAllAsync(query);

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal(user.Username, result.Items[0].Username);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsDto_WhenFound()
    {
        var user = new User { Id = Guid.NewGuid(), Username = "jdoe", Email = "jdoe@example.com", Role = UserRole.Admin };
        _repository.Setup(r => r.GetByIdAsync(user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var result = await _sut.GetByIdAsync(user.Id);

        Assert.NotNull(result);
        Assert.Equal(user.Username, result!.Username);
        Assert.Equal(UserRole.Admin, result.Role);
    }

    [Fact]
    public async Task CreateAsync_CreatesUserAndReturnsDto()
    {
        var dto = new CreateUserDto("jdoe", "jdoe@example.com", UserRole.Librarian);

        var result = await _sut.CreateAsync(dto);

        Assert.Equal(dto.Username, result.Username);
        Assert.Equal(dto.Email, result.Email);
        Assert.Equal(dto.Role, result.Role);
        _repository.Verify(r => r.AddAsync(It.Is<User>(u => u.Username == dto.Username), It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _sut.UpdateAsync(Guid.NewGuid(), new UpdateUserDto("n", "e@e.com", UserRole.Admin));

        Assert.False(result);
        _repository.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesFieldsAndReturnsTrue_WhenFound()
    {
        var user = new User { Id = Guid.NewGuid(), Username = "old", Email = "old@example.com", Role = UserRole.Librarian };
        _repository.Setup(r => r.GetByIdAsync(user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _repository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var dto = new UpdateUserDto("new", "new@example.com", UserRole.Admin);

        var result = await _sut.UpdateAsync(user.Id, dto);

        Assert.True(result);
        Assert.Equal("new", user.Username);
        Assert.Equal("new@example.com", user.Email);
        Assert.Equal(UserRole.Admin, user.Role);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _sut.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
        _repository.Verify(r => r.Remove(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_RemovesAndReturnsTrue_WhenFound()
    {
        var user = new User { Id = Guid.NewGuid(), Username = "n", Email = "e@e.com", Role = UserRole.Librarian };
        _repository.Setup(r => r.GetByIdAsync(user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _repository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.DeleteAsync(user.Id);

        Assert.True(result);
        _repository.Verify(r => r.Remove(user), Times.Once);
    }
}
