using Asp.Versioning;
using LibraryManagementSystemApi.Application.Common;
using LibraryManagementSystemApi.Application.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystemApi.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class UsersController(IUserService userService) : ControllerBase
{
    /// <summary>Gets a paged list of system users, optionally filtered by username, email, and/or role.</summary>
    /// <param name="query">Filter and pagination parameters. Multiple filters combine with AND.</param>
    /// <response code="200">Returns the matching page of users.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<UserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<UserDto>>> GetAll([FromQuery] UserQueryParameters query, CancellationToken cancellationToken)
    {
        return Ok(await userService.GetAllAsync(query, cancellationToken));
    }

    /// <summary>Gets a single system user by their unique identifier.</summary>
    /// <param name="id">The user's ID.</param>
    /// <response code="200">The user was found.</response>
    /// <response code="404">No user exists with the given ID.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var user = await userService.GetByIdAsync(id, cancellationToken);
        return user is null ? NotFound() : Ok(user);
    }

    /// <summary>Creates a new system user (Admin or Librarian).</summary>
    /// <param name="dto">The user's username, email, and role. Username and email must be unique among active (non-deleted) users.</param>
    /// <response code="201">The user was created.</response>
    [HttpPost]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<UserDto>> Create(CreateUserDto dto, CancellationToken cancellationToken)
    {
        var created = await userService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id, version = "1.0" }, created);
    }

    /// <summary>Updates an existing system user's username, email, and role.</summary>
    /// <param name="id">The user's ID.</param>
    /// <param name="dto">The new username, email, and role.</param>
    /// <response code="204">The user was updated.</response>
    /// <response code="404">No user exists with the given ID.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateUserDto dto, CancellationToken cancellationToken)
    {
        var updated = await userService.UpdateAsync(id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    /// <summary>Soft-deletes a system user. The record is excluded from future reads but not physically removed.</summary>
    /// <param name="id">The user's ID.</param>
    /// <response code="204">The user was deleted.</response>
    /// <response code="404">No user exists with the given ID.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await userService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
