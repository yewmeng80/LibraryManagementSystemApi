using LibraryManagementSystemApi.Application.Common;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Repositories;

namespace LibraryManagementSystemApi.Application.Members;

public class MemberService(IMemberRepository repository) : IMemberService
{
    public async Task<PagedResult<MemberDto>> GetAllAsync(MemberQueryParameters query, CancellationToken cancellationToken = default)
    {
        var (members, totalCount) = await repository.GetAllAsync(query, cancellationToken);
        return new PagedResult<MemberDto>(members.Select(ToDto).ToList(), totalCount, query.Page, query.PageSize);
    }

    public async Task<MemberDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var member = await repository.GetByIdAsync(id, cancellationToken);
        return member is null ? null : ToDto(member);
    }

    public async Task<MemberDto> CreateAsync(CreateMemberDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.MembershipNo))
        {
            throw new ArgumentException("Membership number cannot be null or empty.");
        }

        var member = new Member
        {
            FullName = dto.FullName,
            Email = dto.Email,
            MembershipNo = dto.MembershipNo
        };

        await repository.AddAsync(member, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return ToDto(member);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateMemberDto dto, CancellationToken cancellationToken = default)
    {
        var member = await repository.GetByIdAsync(id, cancellationToken);
        if (member is null)
        {
            return false;
        }

        member.FullName = dto.FullName;
        member.Email = dto.Email;
        member.MembershipNo = dto.MembershipNo;

        repository.Update(member);
        return await repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var member = await repository.GetByIdAsync(id, cancellationToken);
        if (member is null)
        {
            return false;
        }

        repository.Remove(member);
        return await repository.SaveChangesAsync(cancellationToken);
    }

    private static MemberDto ToDto(Member member) =>
        new(member.Id, member.FullName, member.Email, member.MembershipNo, member.CreatedBy, member.CreatedAtUtc, member.LastModifiedBy, member.LastModifiedAtUtc);
}
