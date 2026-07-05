using LibraryManagementSystemApi.Domain.Common;

namespace LibraryManagementSystemApi.Domain.Entities;

public class Book : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;

    public ICollection<BookCopy> BookCopies { get; set; } = new List<BookCopy>();
}
