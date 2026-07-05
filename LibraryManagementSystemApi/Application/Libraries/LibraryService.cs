using LibraryManagementSystemApi.Application.Common;
using LibraryManagementSystemApi.Domain.Entities;
using LibraryManagementSystemApi.Infrastructure.Repositories;

namespace LibraryManagementSystemApi.Application.Libraries;

public class LibraryService(ILibraryRepository repository) : ILibraryService
{
    public async Task<PagedResult<LibraryDto>> GetAllAsync(LibraryQueryParameters query, CancellationToken cancellationToken = default)
    {
        var (libraries, totalCount) = await repository.GetAllAsync(query, cancellationToken);
        return new PagedResult<LibraryDto>(libraries.Select(ToDto).ToList(), totalCount, query.Page, query.PageSize);
    }

    public async Task<LibraryDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var library = await repository.GetByIdAsync(id, cancellationToken);
        return library is null ? null : ToDto(library);
    }

    public async Task<LibraryDto> CreateAsync(CreateLibraryDto dto, CancellationToken cancellationToken = default)
    {
        var library = new Library
        {
            Name = dto.Name,
            Address = dto.Address,
            Phone = dto.Phone
        };

        await repository.AddAsync(library, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return ToDto(library);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateLibraryDto dto, CancellationToken cancellationToken = default)
    {
        var library = await repository.GetByIdAsync(id, cancellationToken);
        if (library is null)
        {
            return false;
        }

        library.Name = dto.Name;
        library.Address = dto.Address;
        library.Phone = dto.Phone;

        repository.Update(library);
        return await repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var library = await repository.GetByIdAsync(id, cancellationToken);
        if (library is null)
        {
            return false;
        }

        repository.Remove(library);
        return await repository.SaveChangesAsync(cancellationToken);
    }

    private static LibraryDto ToDto(Library library) =>
        new(library.Id, library.Name, library.Address, library.Phone, library.CreatedBy, library.CreatedAtUtc, library.LastModifiedBy, library.LastModifiedAtUtc);
}
