namespace LibraryManagementSystemApi.Infrastructure.Services;

public interface ICurrentUserService
{
    Guid UserId { get; }
}
