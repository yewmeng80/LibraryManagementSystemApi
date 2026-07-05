using LibraryManagementSystemApi.Application.Libraries;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Repositories;
using Moq;

namespace LibraryManagementSystemApi.UnitTests.Application.Libraries;

public class LibraryServiceTests
{
    private readonly Mock<ILibraryRepository> _repository = new();
    private readonly LibraryService _sut;

    public LibraryServiceTests()
    {
        _sut = new LibraryService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult_MappedFromRepository()
    {
        var library = new Library { Id = Guid.NewGuid(), Name = "Central", Address = "1 Main St", Phone = "555" };
        var query = new LibraryQueryParameters();
        _repository.Setup(r => r.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Library> { library }, 1));

        var result = await _sut.GetAllAsync(query);

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal(library.Name, result.Items[0].Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Library?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsDto_WhenFound()
    {
        var library = new Library { Id = Guid.NewGuid(), Name = "Central", Address = "1 Main St", Phone = "555" };
        _repository.Setup(r => r.GetByIdAsync(library.Id, It.IsAny<CancellationToken>())).ReturnsAsync(library);

        var result = await _sut.GetByIdAsync(library.Id);

        Assert.NotNull(result);
        Assert.Equal(library.Name, result!.Name);
    }

    [Fact]
    public async Task CreateAsync_CreatesLibraryAndReturnsDto()
    {
        var dto = new CreateLibraryDto("Central", "1 Main St", "555");

        var result = await _sut.CreateAsync(dto);

        Assert.Equal(dto.Name, result.Name);
        Assert.Equal(dto.Address, result.Address);
        Assert.Equal(dto.Phone, result.Phone);
        _repository.Verify(r => r.AddAsync(It.Is<Library>(l => l.Name == dto.Name), It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Library?)null);

        var result = await _sut.UpdateAsync(Guid.NewGuid(), new UpdateLibraryDto("N", "A", "P"));

        Assert.False(result);
        _repository.Verify(r => r.Update(It.IsAny<Library>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesFieldsAndReturnsTrue_WhenFound()
    {
        var library = new Library { Id = Guid.NewGuid(), Name = "Old", Address = "Old", Phone = "Old" };
        _repository.Setup(r => r.GetByIdAsync(library.Id, It.IsAny<CancellationToken>())).ReturnsAsync(library);
        _repository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var dto = new UpdateLibraryDto("New", "New Addr", "New Phone");

        var result = await _sut.UpdateAsync(library.Id, dto);

        Assert.True(result);
        Assert.Equal("New", library.Name);
        Assert.Equal("New Addr", library.Address);
        Assert.Equal("New Phone", library.Phone);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Library?)null);

        var result = await _sut.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
        _repository.Verify(r => r.Remove(It.IsAny<Library>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_RemovesAndReturnsTrue_WhenFound()
    {
        var library = new Library { Id = Guid.NewGuid(), Name = "N", Address = "A", Phone = "P" };
        _repository.Setup(r => r.GetByIdAsync(library.Id, It.IsAny<CancellationToken>())).ReturnsAsync(library);
        _repository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.DeleteAsync(library.Id);

        Assert.True(result);
        _repository.Verify(r => r.Remove(library), Times.Once);
    }
}
