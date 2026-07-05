using LibraryManagementSystemApi.Application.Books;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Repositories;
using Moq;

namespace LibraryManagementSystemApi.UnitTests.Application.Books;

public class BookServiceTests
{
    private readonly Mock<IBookRepository> _repository = new();
    private readonly BookService _sut;

    public BookServiceTests()
    {
        _sut = new BookService(_repository.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult_MappedFromRepository()
    {
        var book = new Book { Id = Guid.NewGuid(), Title = "Clean Code", Author = "Robert C. Martin", Isbn = "111" };
        var query = new BookQueryParameters { Page = 2, PageSize = 5 };
        _repository.Setup(r => r.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<Book> { book }, 11));

        var result = await _sut.GetAllAsync(query);

        Assert.Equal(11, result.TotalCount);
        Assert.Equal(2, result.Page);
        Assert.Equal(5, result.PageSize);
        Assert.Single(result.Items);
        Assert.Equal(book.Id, result.Items[0].Id);
        Assert.Equal(book.Title, result.Items[0].Title);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Book?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsDto_WhenFound()
    {
        var book = new Book { Id = Guid.NewGuid(), Title = "Clean Code", Author = "Robert C. Martin", Isbn = "111" };
        _repository.Setup(r => r.GetByIdAsync(book.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(book);

        var result = await _sut.GetByIdAsync(book.Id);

        Assert.NotNull(result);
        Assert.Equal(book.Title, result!.Title);
    }

    [Fact]
    public async Task CreateAsync_ThrowsArgumentException_WhenIsbnEmpty()
    {
        var dto = new CreateBookDto("Title", "Author", "");

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(dto));

        _repository.Verify(r => r.AddAsync(It.IsAny<Book>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CreatesBookAndReturnsDto_WhenValid()
    {
        var dto = new CreateBookDto("Clean Code", "Robert C. Martin", "9780132350884");

        var result = await _sut.CreateAsync(dto);

        Assert.Equal(dto.Title, result.Title);
        Assert.Equal(dto.Author, result.Author);
        Assert.Equal(dto.Isbn, result.Isbn);
        _repository.Verify(r => r.AddAsync(It.Is<Book>(b => b.Isbn == dto.Isbn), It.IsAny<CancellationToken>()), Times.Once);
        _repository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Book?)null);

        var result = await _sut.UpdateAsync(Guid.NewGuid(), new UpdateBookDto("T", "A", "I"));

        Assert.False(result);
        _repository.Verify(r => r.Update(It.IsAny<Book>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesFieldsAndReturnsTrue_WhenFound()
    {
        var book = new Book { Id = Guid.NewGuid(), Title = "Old", Author = "Old Author", Isbn = "Old Isbn" };
        _repository.Setup(r => r.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);
        _repository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var dto = new UpdateBookDto("New Title", "New Author", "New Isbn");

        var result = await _sut.UpdateAsync(book.Id, dto);

        Assert.True(result);
        Assert.Equal("New Title", book.Title);
        Assert.Equal("New Author", book.Author);
        Assert.Equal("New Isbn", book.Isbn);
        _repository.Verify(r => r.Update(book), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        _repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Book?)null);

        var result = await _sut.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
        _repository.Verify(r => r.Remove(It.IsAny<Book>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_RemovesAndReturnsTrue_WhenFound()
    {
        var book = new Book { Id = Guid.NewGuid(), Title = "T", Author = "A", Isbn = "I" };
        _repository.Setup(r => r.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);
        _repository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.DeleteAsync(book.Id);

        Assert.True(result);
        _repository.Verify(r => r.Remove(book), Times.Once);
    }
}
