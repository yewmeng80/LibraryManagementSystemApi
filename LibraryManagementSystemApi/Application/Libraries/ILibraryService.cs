using LibraryManagementSystemApi.Application.Common;

namespace LibraryManagementSystemApi.Application.Libraries;

public interface ILibraryService
{
    Task<PagedResult<LibraryDto>> GetAllAsync(LibraryQueryParameters query, CancellationToken cancellationToken = default);
    Task<LibraryDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<LibraryDto> CreateAsync(CreateLibraryDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid id, UpdateLibraryDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
