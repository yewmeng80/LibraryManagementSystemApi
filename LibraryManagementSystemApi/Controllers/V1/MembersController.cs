using Asp.Versioning;
using LibraryManagementSystemApi.Application.Common;
using LibraryManagementSystemApi.Application.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystemApi.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
public class MembersController(IMemberService memberService) : ControllerBase
{
    /// <summary>Gets a paged list of members, optionally filtered by full name, email, and/or membership number.</summary>
    /// <param name="query">Filter and pagination parameters. Multiple filters combine with AND.</param>
    /// <response code="200">Returns the matching page of members.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<MemberDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<MemberDto>>> GetAll([FromQuery] MemberQueryParameters query, CancellationToken cancellationToken)
    {
        return Ok(await memberService.GetAllAsync(query, cancellationToken));
    }

    /// <summary>Gets a single member by their unique identifier.</summary>
    /// <param name="id">The member's ID.</param>
    /// <response code="200">The member was found.</response>
    /// <response code="404">No member exists with the given ID.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(MemberDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MemberDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var member = await memberService.GetByIdAsync(id, cancellationToken);
        return member is null ? NotFound() : Ok(member);
    }

    /// <summary>Registers a new library member.</summary>
    /// <param name="dto">The member's full name, email, and membership number. Email and membership number must be unique among active (non-deleted) members.</param>
    /// <response code="201">The member was created.</response>
    [HttpPost]
    [ProducesResponseType(typeof(MemberDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<MemberDto>> Create(CreateMemberDto dto, CancellationToken cancellationToken)
    {
        var created = await memberService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id, version = "1.0" }, created);
    }

    /// <summary>Updates an existing member's full name, email, and membership number.</summary>
    /// <param name="id">The member's ID.</param>
    /// <param name="dto">The new full name, email, and membership number.</param>
    /// <response code="204">The member was updated.</response>
    /// <response code="404">No member exists with the given ID.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateMemberDto dto, CancellationToken cancellationToken)
    {
        var updated = await memberService.UpdateAsync(id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    /// <summary>Soft-deletes a member. The record is excluded from future reads but not physically removed.</summary>
    /// <param name="id">The member's ID.</param>
    /// <response code="204">The member was deleted.</response>
    /// <response code="404">No member exists with the given ID.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await memberService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
