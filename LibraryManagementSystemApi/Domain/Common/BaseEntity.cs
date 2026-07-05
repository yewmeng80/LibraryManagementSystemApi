namespace LibraryManagementSystemApi.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public Guid LastModifiedBy { get; set; }
    public DateTime LastModifiedAtUtc { get; set; }
    public bool IsDeleted { get; set; }
}
