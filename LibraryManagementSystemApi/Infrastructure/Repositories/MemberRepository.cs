using LibraryManagementSystemApi.Application.Members;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemApi.Infrastructure.Repositories;

public class MemberRepository(ApplicationDbContext dbContext) : IMemberRepository
{
    public async Task<(List<Member> Items, int TotalCount)> GetAllAsync(MemberQueryParameters query, CancellationToken cancellationToken = default)
    {
        var members = dbContext.Members.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.FullName))
        {
            members = members.Where(m => m.FullName.Contains(query.FullName));
        }

        if (!string.IsNullOrWhiteSpace(query.Email))
        {
            members = members.Where(m => m.Email.Contains(query.Email));
        }

        if (!string.IsNullOrWhiteSpace(query.MembershipNo))
        {
            members = members.Where(m => m.MembershipNo.Contains(query.MembershipNo));
        }

        var totalCount = await members.CountAsync(cancellationToken);
        var items = await members
            .OrderBy(m => m.FullName)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Members.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);

    public async Task AddAsync(Member member, CancellationToken cancellationToken = default) =>
        await dbContext.Members.AddAsync(member, cancellationToken);

    public void Update(Member member) => dbContext.Members.Update(member);

    public void Remove(Member member) => dbContext.Members.Remove(member);

    public async Task<bool> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await dbContext.SaveChangesAsync(cancellationToken) >= 0;
}
