using System.Net.Http.Json;
using System.Text.Json;

namespace LibraryManagementSystemApi.IntegrationTests;

[Collection("IntegrationTests")]
public class AuditStampingTests
{
    private readonly HttpClient _client;

    public AuditStampingTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-Api-Key", CustomWebApplicationFactory.ApiKey);
    }

    [Fact]
    public async Task CreateThenUpdate_KeepsCreatedFields_ButAdvancesLastModifiedAtUtc()
    {
        var libraryId = await _client.CreateLibraryAsync();
        var created = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/libraries/{libraryId}");

        var createdBy = created.GetProperty("createdBy").GetGuid();
        var createdAtUtc = created.GetProperty("createdAtUtc").GetDateTime();
        var lastModifiedAtUtcAfterCreate = created.GetProperty("lastModifiedAtUtc").GetDateTime();

        Assert.NotEqual(Guid.Empty, createdBy);

        await Task.Delay(50); // ensure the clock advances measurably between create and update

        await _client.PutAsJsonAsync($"/api/v1/libraries/{libraryId}", new { name = "Updated Name", address = "Updated Address", phone = "555-0200" });

        var afterUpdate = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/libraries/{libraryId}");

        Assert.Equal(createdBy, afterUpdate.GetProperty("createdBy").GetGuid());
        Assert.Equal(createdAtUtc, afterUpdate.GetProperty("createdAtUtc").GetDateTime());
        Assert.True(afterUpdate.GetProperty("lastModifiedAtUtc").GetDateTime() > lastModifiedAtUtcAfterCreate);
    }
}
