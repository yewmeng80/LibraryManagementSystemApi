using System.Net;
using System.Net.Http.Json;
using LibraryManagementSystemApi.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementSystemApi.IntegrationTests;

[Collection("IntegrationTests")]
public class SoftDeleteTests
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public SoftDeleteTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-Api-Key", CustomWebApplicationFactory.ApiKey);
    }

    [Fact]
    public async Task DeletedLibrary_DisappearsFromApi_ButRowStillExistsInDatabase()
    {
        var libraryId = await _client.CreateLibraryAsync();

        var deleteResponse = await _client.DeleteAsync($"/api/v1/libraries/{libraryId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/api/v1/libraries/{libraryId}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var library = await dbContext.Libraries.IgnoreQueryFilters().FirstOrDefaultAsync(l => l.Id == libraryId);

        Assert.NotNull(library);
        Assert.True(library.IsDeleted);
    }

    [Fact]
    public async Task DeletedMember_ExcludedFromGetAll_ButRowStillExistsInDatabase()
    {
        var membershipNo = Guid.NewGuid().ToString("N")[..10];
        var memberId = await _client.CreateMemberAsync(membershipNo);

        var deleteResponse = await _client.DeleteAsync($"/api/v1/members/{memberId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var allMembers = await _client.GetFromJsonAsync<System.Text.Json.JsonElement>($"/api/v1/members?membershipNo={membershipNo}");
        Assert.Equal(0, allMembers.GetProperty("totalCount").GetInt32());

        using var scope = _factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var member = await dbContext.Members.IgnoreQueryFilters().FirstOrDefaultAsync(m => m.Id == memberId);

        Assert.NotNull(member);
        Assert.True(member.IsDeleted);
    }
}
