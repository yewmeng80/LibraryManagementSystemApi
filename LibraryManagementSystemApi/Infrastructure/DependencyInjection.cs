using LibraryManagementSystemApi.Infrastructure.Persistence;
using LibraryManagementSystemApi.Infrastructure.Repositories;
using LibraryManagementSystemApi.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var connectionString = environment.IsDevelopment()
            ? configuration.GetConnectionString("DefaultConnection")
            : GetConnectionStringFromSecretManager(configuration, environment);

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<ILibraryRepository, LibraryRepository>();
        services.AddScoped<IMemberRepository, MemberRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IBookCopyRepository, BookCopyRepository>();
        services.AddScoped<IBookLoanRepository, BookLoanRepository>();

        return services;
    }

    private static string GetConnectionStringFromSecretManager(IConfiguration configuration, IHostEnvironment environment)
    {
        // TODO: secret manager not yet decided (e.g. Azure Key Vault, AWS Secrets Manager, HashiCorp Vault).
        // Wire up the chosen provider here to fetch "DefaultConnection" for the current environment.
        throw new NotImplementedException(
            $"Connection string retrieval from a secret manager is not yet implemented for the '{environment.EnvironmentName}' environment.");
    }
}
