using LibraryManagementSystemApi.Application.BookLoans;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Domain.Enums;
using LibraryManagementSystemApi.Infrastructure.Repositories;
using Moq;

namespace LibraryManagementSystemApi.UnitTests.Application.BookLoans;

public class BookLoanServiceTests
{
    private readonly Mock<IBookLoanRepository> _bookLoanRepository = new();
    private readonly Mock<IBookCopyRepository> _bookCopyRepository = new();
    private readonly Mock<IMemberRepository> _memberRepository = new();
    private readonly BookLoanService _sut;

    public BookLoanServiceTests()
    {
        _sut = new BookLoanService(_bookLoanRepository.Object, _bookCopyRepository.Object, _memberRepository.Object);
    }

    private static Member MakeMember() => new() { Id = Guid.NewGuid(), FullName = "Jane", Email = "jane@example.com", MembershipNo = "M-1" };

    private static BookCopy MakeCopy(BookCopyStatus status = BookCopyStatus.Available) =>
        new() { Id = Guid.NewGuid(), LibraryId = Guid.NewGuid(), BookId = Guid.NewGuid(), Barcode = "BC-1", Status = status };

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult_MappedFromRepository()
    {
        var loan = new BookLoan { Id = Guid.NewGuid(), MemberId = Guid.NewGuid(), BookCopyId = Guid.NewGuid(), LoanDate = DateTime.UtcNow, DueDate = DateTime.UtcNow.AddDays(14) };
        var query = new BookLoanQueryParameters();
        _bookLoanRepository.Setup(r => r.GetAllAsync(query, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<BookLoan> { loan }, 1));

        var result = await _sut.GetAllAsync(query);

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
        Assert.Equal(loan.Id, result.Items[0].Id);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _bookLoanRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookLoan?)null);

        var result = await _sut.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ThrowsArgumentException_WhenMemberNotFound()
    {
        var dto = new CreateBookLoanDto(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.AddDays(14));
        _memberRepository.Setup(r => r.GetByIdAsync(dto.MemberId, It.IsAny<CancellationToken>())).ReturnsAsync((Member?)null);

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(dto));

        _bookLoanRepository.Verify(r => r.AddAsync(It.IsAny<BookLoan>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ThrowsArgumentException_WhenBookCopyNotFound()
    {
        var member = MakeMember();
        var dto = new CreateBookLoanDto(member.Id, Guid.NewGuid(), DateTime.UtcNow.AddDays(14));
        _memberRepository.Setup(r => r.GetByIdAsync(member.Id, It.IsAny<CancellationToken>())).ReturnsAsync(member);
        _bookCopyRepository.Setup(r => r.GetByIdAsync(dto.BookCopyId, It.IsAny<CancellationToken>())).ReturnsAsync((BookCopy?)null);

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(dto));

        _bookLoanRepository.Verify(r => r.AddAsync(It.IsAny<BookLoan>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ThrowsInvalidOperationException_WhenCopyNotAvailable()
    {
        var member = MakeMember();
        var copy = MakeCopy(BookCopyStatus.Borrowed);
        var dto = new CreateBookLoanDto(member.Id, copy.Id, DateTime.UtcNow.AddDays(14));
        _memberRepository.Setup(r => r.GetByIdAsync(member.Id, It.IsAny<CancellationToken>())).ReturnsAsync(member);
        _bookCopyRepository.Setup(r => r.GetByIdAsync(copy.Id, It.IsAny<CancellationToken>())).ReturnsAsync(copy);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.CreateAsync(dto));

        _bookLoanRepository.Verify(r => r.AddAsync(It.IsAny<BookLoan>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_CreatesLoanAndFlipsCopyToBorrowed_WhenValid()
    {
        var member = MakeMember();
        var copy = MakeCopy(BookCopyStatus.Available);
        var dueDate = DateTime.UtcNow.AddDays(14);
        var dto = new CreateBookLoanDto(member.Id, copy.Id, dueDate);
        _memberRepository.Setup(r => r.GetByIdAsync(member.Id, It.IsAny<CancellationToken>())).ReturnsAsync(member);
        _bookCopyRepository.Setup(r => r.GetByIdAsync(copy.Id, It.IsAny<CancellationToken>())).ReturnsAsync(copy);

        var result = await _sut.CreateAsync(dto);

        Assert.Equal(member.Id, result.MemberId);
        Assert.Equal(copy.Id, result.BookCopyId);
        Assert.Equal(dueDate, result.DueDate);
        Assert.Null(result.ReturnedAtUtc);
        Assert.Equal(BookCopyStatus.Borrowed, copy.Status);
        _bookCopyRepository.Verify(r => r.Update(copy), Times.Once);
        _bookLoanRepository.Verify(r => r.AddAsync(It.IsAny<BookLoan>(), It.IsAny<CancellationToken>()), Times.Once);
        _bookLoanRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReturnAsync_ReturnsFalse_WhenLoanNotFound()
    {
        _bookLoanRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookLoan?)null);

        var result = await _sut.ReturnAsync(Guid.NewGuid());

        Assert.False(result);
    }

    [Fact]
    public async Task ReturnAsync_ThrowsInvalidOperationException_WhenAlreadyReturned()
    {
        var loan = new BookLoan { Id = Guid.NewGuid(), MemberId = Guid.NewGuid(), BookCopyId = Guid.NewGuid(), LoanDate = DateTime.UtcNow.AddDays(-1), DueDate = DateTime.UtcNow.AddDays(13), ReturnedAtUtc = DateTime.UtcNow };
        _bookLoanRepository.Setup(r => r.GetByIdAsync(loan.Id, It.IsAny<CancellationToken>())).ReturnsAsync(loan);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.ReturnAsync(loan.Id));
    }

    [Fact]
    public async Task ReturnAsync_SetsReturnedAtUtcAndFlipsCopyToAvailable_WhenValid()
    {
        var copy = MakeCopy(BookCopyStatus.Borrowed);
        var loan = new BookLoan { Id = Guid.NewGuid(), MemberId = Guid.NewGuid(), BookCopyId = copy.Id, LoanDate = DateTime.UtcNow.AddDays(-1), DueDate = DateTime.UtcNow.AddDays(13), ReturnedAtUtc = null };
        _bookLoanRepository.Setup(r => r.GetByIdAsync(loan.Id, It.IsAny<CancellationToken>())).ReturnsAsync(loan);
        _bookCopyRepository.Setup(r => r.GetByIdAsync(copy.Id, It.IsAny<CancellationToken>())).ReturnsAsync(copy);
        _bookLoanRepository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.ReturnAsync(loan.Id);

        Assert.True(result);
        Assert.NotNull(loan.ReturnedAtUtc);
        Assert.Equal(BookCopyStatus.Available, copy.Status);
        _bookLoanRepository.Verify(r => r.Update(loan), Times.Once);
        _bookCopyRepository.Verify(r => r.Update(copy), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        _bookLoanRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookLoan?)null);

        var result = await _sut.DeleteAsync(Guid.NewGuid());

        Assert.False(result);
        _bookLoanRepository.Verify(r => r.Remove(It.IsAny<BookLoan>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_RemovesAndReturnsTrue_WhenFound()
    {
        var loan = new BookLoan { Id = Guid.NewGuid(), MemberId = Guid.NewGuid(), BookCopyId = Guid.NewGuid(), LoanDate = DateTime.UtcNow, DueDate = DateTime.UtcNow.AddDays(14) };
        _bookLoanRepository.Setup(r => r.GetByIdAsync(loan.Id, It.IsAny<CancellationToken>())).ReturnsAsync(loan);
        _bookLoanRepository.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.DeleteAsync(loan.Id);

        Assert.True(result);
        _bookLoanRepository.Verify(r => r.Remove(loan), Times.Once);
    }
}
