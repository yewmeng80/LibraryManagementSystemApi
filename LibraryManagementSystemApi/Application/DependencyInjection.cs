using LibraryManagementSystemApi.Application.BookCopies;
using LibraryManagementSystemApi.Application.BookLoans;
using LibraryManagementSystemApi.Application.Books;
using LibraryManagementSystemApi.Application.Libraries;
using LibraryManagementSystemApi.Application.Members;
using LibraryManagementSystemApi.Application.Users;

namespace LibraryManagementSystemApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<ILibraryService, LibraryService>();
        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IBookCopyService, BookCopyService>();
        services.AddScoped<IBookLoanService, BookLoanService>();
        return services;
    }
}
