using Asp.Versioning;
using LibraryManagementSystemApi.Application.BookCopies;
using LibraryManagementSystemApi.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystemApi.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class BookCopiesController(IBookCopyService bookCopyService) : ControllerBase
{
    /// <summary>Gets a paged list of physical book copies, optionally filtered by library, book, and/or status.</summary>
    /// <param name="query">Filter and pagination parameters. Multiple filters combine with AND.</param>
    /// <response code="200">Returns the matching page of book copies.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<BookCopyDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BookCopyDto>>> GetAll([FromQuery] BookCopyQueryParameters query, CancellationToken cancellationToken)
    {
        return Ok(await bookCopyService.GetAllAsync(query, cancellationToken));
    }

    /// <summary>Gets a single book copy by its unique identifier.</summary>
    /// <param name="id">The book copy's ID.</param>
    /// <response code="200">The book copy was found.</response>
    /// <response code="404">No book copy exists with the given ID.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BookCopyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookCopyDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var bookCopy = await bookCopyService.GetByIdAsync(id, cancellationToken);
        return bookCopy is null ? NotFound() : Ok(bookCopy);
    }

    /// <summary>
    /// Registers a new physical copy of a book at a library. This is how "quantity" is represented:
    /// a book with multiple copies at a library has multiple BookCopy rows, each independently borrowable.
    /// </summary>
    /// <param name="dto">The owning library and book IDs (both must already exist) and a unique barcode. Status defaults to Available.</param>
    /// <response code="201">The book copy was created.</response>
    /// <response code="400">The referenced library or book does not exist, or the barcode is missing.</response>
    [HttpPost]
    [ProducesResponseType(typeof(BookCopyDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BookCopyDto>> Create(CreateBookCopyDto dto, CancellationToken cancellationToken)
    {
        var created = await bookCopyService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id, version = "1.0" }, created);
    }

    /// <summary>Updates a book copy's barcode and status (e.g. marking it Lost or under Maintenance). The library and book it belongs to cannot be changed.</summary>
    /// <param name="id">The book copy's ID.</param>
    /// <param name="dto">The new barcode and status.</param>
    /// <response code="204">The book copy was updated.</response>
    /// <response code="404">No book copy exists with the given ID.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateBookCopyDto dto, CancellationToken cancellationToken)
    {
        var updated = await bookCopyService.UpdateAsync(id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    /// <summary>Soft-deletes a book copy. The record is excluded from future reads but not physically removed.</summary>
    /// <param name="id">The book copy's ID.</param>
    /// <response code="204">The book copy was deleted.</response>
    /// <response code="404">No book copy exists with the given ID.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await bookCopyService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
