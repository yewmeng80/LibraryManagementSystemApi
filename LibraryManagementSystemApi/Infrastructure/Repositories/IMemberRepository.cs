using LibraryManagementSystemApi.Application.Members;
using LibraryManagementSystemApi.Domain.Entities;

namespace LibraryManagementSystemApi.Infrastructure.Repositories;

public interface IMemberRepository
{
    Task<(List<Member> Items, int TotalCount)> GetAllAsync(MemberQueryParameters query, CancellationToken cancellationToken = default);
    Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Member member, CancellationToken cancellationToken = default);
    void Update(Member member);
    void Remove(Member member);
    Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default);
}
