using Asp.Versioning;
using LibraryManagementSystemApi.Application.Books;
using LibraryManagementSystemApi.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystemApi.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class BooksController(IBookService bookService) : ControllerBase
{
    /// <summary>Gets a paged list of books, optionally filtered by title, author, and/or ISBN.</summary>
    /// <param name="query">Filter and pagination parameters. Multiple filters combine with AND.</param>
    /// <response code="200">Returns the matching page of books.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<BookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BookDto>>> GetAll([FromQuery] BookQueryParameters query, CancellationToken cancellationToken)
    {
        return Ok(await bookService.GetAllAsync(query, cancellationToken));
    }

    /// <summary>Gets a single book by its unique identifier.</summary>
    /// <param name="id">The book's ID.</param>
    /// <response code="200">The book was found.</response>
    /// <response code="404">No book exists with the given ID.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var book = await bookService.GetByIdAsync(id, cancellationToken);
        return book is null ? NotFound() : Ok(book);
    }

    /// <summary>Adds a new book to the catalog.</summary>
    /// <param name="dto">The book's title, author, and ISBN. ISBN must be unique among active (non-deleted) books.</param>
    /// <response code="201">The book was created.</response>
    [HttpPost]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<BookDto>> Create(CreateBookDto dto, CancellationToken cancellationToken)
    {
        var created = await bookService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id, version = "1.0" }, created);
    }

    /// <summary>Updates an existing book's title, author, and ISBN.</summary>
    /// <param name="id">The book's ID.</param>
    /// <param name="dto">The new title, author, and ISBN.</param>
    /// <response code="204">The book was updated.</response>
    /// <response code="404">No book exists with the given ID.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateBookDto dto, CancellationToken cancellationToken)
    {
        var updated = await bookService.UpdateAsync(id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    /// <summary>Soft-deletes a book. The record is excluded from future reads but not physically removed.</summary>
    /// <param name="id">The book's ID.</param>
    /// <response code="204">The book was deleted.</response>
    /// <response code="404">No book exists with the given ID.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await bookService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
