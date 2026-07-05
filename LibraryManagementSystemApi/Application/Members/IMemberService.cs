using LibraryManagementSystemApi.Application.Common;

namespace LibraryManagementSystemApi.Application.Members;

public interface IMemberService
{
    Task<PagedResult<MemberDto>> GetAllAsync(MemberQueryParameters query, CancellationToken cancellationToken = default);
    Task<MemberDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<MemberDto> CreateAsync(CreateMemberDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid id, UpdateMemberDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
