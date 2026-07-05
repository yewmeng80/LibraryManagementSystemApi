using Asp.Versioning;
using LibraryManagementSystemApi.Application.Common;
using LibraryManagementSystemApi.Application.Libraries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystemApi.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class LibrariesController(ILibraryService libraryService) : ControllerBase
{
    /// <summary>Gets a paged list of libraries, optionally filtered by name.</summary>
    /// <param name="query">Filter and pagination parameters.</param>
    /// <response code="200">Returns the matching page of libraries.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<LibraryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<LibraryDto>>> GetAll([FromQuery] LibraryQueryParameters query, CancellationToken cancellationToken)
    {
        return Ok(await libraryService.GetAllAsync(query, cancellationToken));
    }

    /// <summary>Gets a single library by its unique identifier.</summary>
    /// <param name="id">The library's ID.</param>
    /// <response code="200">The library was found.</response>
    /// <response code="404">No library exists with the given ID.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(LibraryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LibraryDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var library = await libraryService.GetByIdAsync(id, cancellationToken);
        return library is null ? NotFound() : Ok(library);
    }

    /// <summary>Adds a new library branch.</summary>
    /// <param name="dto">The library's name, address, and phone number.</param>
    /// <response code="201">The library was created.</response>
    [HttpPost]
    [ProducesResponseType(typeof(LibraryDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<LibraryDto>> Create(CreateLibraryDto dto, CancellationToken cancellationToken)
    {
        var created = await libraryService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id, version = "1.0" }, created);
    }

    /// <summary>Updates an existing library's name, address, and phone number.</summary>
    /// <param name="id">The library's ID.</param>
    /// <param name="dto">The new name, address, and phone number.</param>
    /// <response code="204">The library was updated.</response>
    /// <response code="404">No library exists with the given ID.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateLibraryDto dto, CancellationToken cancellationToken)
    {
        var updated = await libraryService.UpdateAsync(id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    /// <summary>Soft-deletes a library. The record is excluded from future reads but not physically removed.</summary>
    /// <param name="id">The library's ID.</param>
    /// <response code="204">The library was deleted.</response>
    /// <response code="404">No library exists with the given ID.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await libraryService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
