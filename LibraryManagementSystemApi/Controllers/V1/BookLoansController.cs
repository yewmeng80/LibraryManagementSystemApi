using Asp.Versioning;
using LibraryManagementSystemApi.Application.BookLoans;
using LibraryManagementSystemApi.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystemApi.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class BookLoansController(IBookLoanService bookLoanService) : ControllerBase
{
    /// <summary>Gets a paged list of book loans, optionally filtered by member, book copy, and/or return status.</summary>
    /// <param name="query">Filter and pagination parameters. Multiple filters combine with AND.</param>
    /// <response code="200">Returns the matching page of loans.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<BookLoanDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BookLoanDto>>> GetAll([FromQuery] BookLoanQueryParameters query, CancellationToken cancellationToken)
    {
        return Ok(await bookLoanService.GetAllAsync(query, cancellationToken));
    }

    /// <summary>Gets a single book loan by its unique identifier.</summary>
    /// <param name="id">The loan's ID.</param>
    /// <response code="200">The loan was found.</response>
    /// <response code="404">No loan exists with the given ID.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BookLoanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookLoanDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var bookLoan = await bookLoanService.GetByIdAsync(id, cancellationToken);
        return bookLoan is null ? NotFound() : Ok(bookLoan);
    }

    /// <summary>
    /// Borrows a book copy for a member. Validates the member and book copy exist and that the copy's
    /// status is Available, then atomically creates the loan (LoanDate = now) and flips the copy to Borrowed.
    /// </summary>
    /// <param name="dto">The member ID, book copy ID, and due date.</param>
    /// <response code="201">The loan was created and the copy marked Borrowed.</response>
    /// <response code="400">The member or book copy does not exist.</response>
    /// <response code="500">The book copy is not currently Available (e.g. already borrowed, lost, or in maintenance).</response>
    [HttpPost]
    [ProducesResponseType(typeof(BookLoanDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookLoanDto>> Create(CreateBookLoanDto dto, CancellationToken cancellationToken)
    {
        var created = await bookLoanService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id, version = "1.0" }, created);
    }

    /// <summary>Marks a loan as returned (sets ReturnedAtUtc to now) and flips its book copy back to Available.</summary>
    /// <param name="id">The loan's ID.</param>
    /// <response code="204">The loan was marked returned and the copy made Available again.</response>
    /// <response code="404">No loan exists with the given ID.</response>
    /// <response code="500">The loan has already been returned.</response>
    [HttpPut("{id:guid}/return")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Return(Guid id, CancellationToken cancellationToken)
    {
        var returned = await bookLoanService.ReturnAsync(id, cancellationToken);
        return returned ? NoContent() : NotFound();
    }

    /// <summary>
    /// Soft-deletes a loan record (an administrative correction, e.g. a data-entry error).
    /// This does not affect the associated book copy's status - use Return for the normal return flow.
    /// </summary>
    /// <param name="id">The loan's ID.</param>
    /// <response code="204">The loan record was deleted.</response>
    /// <response code="404">No loan exists with the given ID.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await bookLoanService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
