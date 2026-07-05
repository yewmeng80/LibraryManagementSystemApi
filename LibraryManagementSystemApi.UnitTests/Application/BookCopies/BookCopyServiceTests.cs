using LibraryManagementSystemApi.Application.BookCopies;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Domain.Enums;
using LibraryManagementSystemApi.Infrastructure.Repositories;
using Moq;

namespace LibraryManagementSystemApi.UnitTests.Application.BookCopies;

public class BookCopyServiceTests
{
    private readonly Mock<IBookCopyRepository> _bookCopyRepository = new();
    private readonly Mock<ILibraryRepository> _libraryRepository = new();
    private readonly Mock<IBookRepository> _bookRepository = new();
    private readonly BookCopyService _sut;

    public BookCopyServiceTests()
    {
        _sut = new BookCopyService(_bookCopyRepository.Object, _libraryRepository.Object, _bookRepository.Object);
    }

    private static Library MakeLibrary() => new() { Id = Guid.NewGuid(), Name = "Central", Address = "A", Phone = "P" };
    private static Book MakeBook() => new() { Id = Guid.NewGuid(), Title = "T", Author = "A", Isbn = "I" };

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult_MappedFromRepository()
    {
        var copy = new BookCopy { Id = Guid.NewGuid(), LibraryId = Guid.NewGuid(), BookId = Guid.NewGuid(), Barcode = "BC-1" };
        var query = new BookCopyQueryParameters();
        _bookCopyRepository.Setup(r => r.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<BookCopy> { copy }, 1));

        var result = await _sut.GetAllAsync(query);

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal(copy.Barcode, result.Items[0].Barcode);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _bookCopyRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookCopy?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ThrowsArgumentException_WhenBarcodeEmpty()
    {
        var dto = new CreateBookCopyDto(Guid.NewGuid(), Guid.NewGuid(), "");

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(dto));

        _libraryRepository.Verify(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ThrowsArgumentException_WhenLibraryNotFound()
    {
        var dto = new CreateBookCopyDto(Guid.NewGuid(), Guid.NewGuid(), "BC-1");
        _libraryRepository.Setup(r => r.GetByIdAsync(dto.LibraryId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Library?)null);

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(dto));

        _bookCopyRepository.Verify(r => r.AddAsync(It.IsAny<BookCopy>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ThrowsArgumentException_WhenBookNotFound()
    {
        var library = MakeLibrary();
        var dto = new CreateBookCopyDto(library.Id, Guid.NewGuid(), "BC-1");
        _libraryRepository.Setup(r => r.GetByIdAsync(library.Id, It.IsAny<CancellationToken>())).ReturnsAsync(library);
        _bookRepository.Setup(r => r.GetByIdAsync(dto.BookId, It.IsAny<CancellationToken>())).ReturnsAsync((Book?)null);

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(dto));

        _bookCopyRepository.Verify(r => r.AddAsync(It.IsAny<BookCopy>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CreatesBookCopyAndReturnsDto_WhenValid()
    {
        var library = MakeLibrary();
        var book = MakeBook();
        var dto = new CreateBookCopyDto(library.Id, book.Id, "BC-1");
        _libraryRepository.Setup(r => r.GetByIdAsync(library.Id, It.IsAny<CancellationToken>())).ReturnsAsync(library);
        _bookRepository.Setup(r => r.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);

        var result = await _sut.CreateAsync(dto);

        Assert.Equal(library.Id, result.LibraryId);
        Assert.Equal(book.Id, result.BookId);
        Assert.Equal("BC-1", result.Barcode);
        Assert.Equal(BookCopyStatus.Available, result.Status);
        _bookCopyRepository.Verify(r => r.AddAsync(It.IsAny<BookCopy>(), It.IsAny<CancellationToken>()), Times.Once);
        _bookCopyRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenNotFound()
    {
        _bookCopyRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookCopy?)null);

        var result = await _sut.UpdateAsync(Guid.NewGuid(), new UpdateBookCopyDto("BC-2", BookCopyStatus.Maintenance));

        Assert.False(result);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesBarcodeAndStatus_WhenFound()
    {
        var copy = new BookCopy { Id = Guid.NewGuid(), LibraryId = Guid.NewGuid(), BookId = Guid.NewGuid(), Barcode = "Old", Status = BookCopyStatus.Available };
        _bookCopyRepository.Setup(r => r.GetByIdAsync(copy.Id, It.IsAny<CancellationToken>())).ReturnsAsync(copy);
        _bookCopyRepository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var dto = new UpdateBookCopyDto("New", BookCopyStatus.Lost);

        var result = await _sut.UpdateAsync(copy.Id, dto);

        Assert.True(result);
        Assert.Equal("New", copy.Barcode);
        Assert.Equal(BookCopyStatus.Lost, copy.Status);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        _bookCopyRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookCopy?)null);

        var result = await _sut.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
        _bookCopyRepository.Verify(r => r.Remove(It.IsAny<BookCopy>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_RemovesAndReturnsTrue_WhenFound()
    {
        var copy = new BookCopy { Id = Guid.NewGuid(), LibraryId = Guid.NewGuid(), BookId = Guid.NewGuid(), Barcode = "BC-1" };
        _bookCopyRepository.Setup(r => r.GetByIdAsync(copy.Id, It.IsAny<CancellationToken>())).ReturnsAsync(copy);
        _bookCopyRepository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.DeleteAsync(copy.Id);

        Assert.True(result);
        _bookCopyRepository.Verify(r => r.Remove(copy), Times.Once);
    }
}
