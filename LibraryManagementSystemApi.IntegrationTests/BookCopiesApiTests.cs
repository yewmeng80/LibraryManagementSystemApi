using System.Net;
using System.Net.Http.Json;

namespace LibraryManagementSystemApi.IntegrationTests;

[Collection("IntegrationTests")]
public class BookCopiesApiTests
{
    private readonly HttpClient _client;

    public BookCopiesApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-Api-Key", CustomWebApplicationFactory.ApiKey);
    }

    [Fact]
    public async Task Create_Fails_WhenLibraryDoesNotExist()
    {
        var bookId = await _client.CreateBookAsync();

        var response = await _client.PostAsJsonAsync("/api/v1/bookcopies", new
        {
            libraryId = Guid.NewGuid(),
            bookId,
            barcode = $"BC-{Guid.NewGuid():N}"
        });

        Assert.False(response.IsSuccessStatusCode);
    }

    [Fact]
    public async Task Create_Fails_WhenBookDoesNotExist()
    {
        var libraryId = await _client.CreateLibraryAsync();

        var response = await _client.PostAsJsonAsync("/api/v1/bookcopies", new
        {
            libraryId,
            bookId = Guid.NewGuid(),
            barcode = $"BC-{Guid.NewGuid():N}"
        });

        Assert.False(response.IsSuccessStatusCode);
    }

    [Fact]
    public async Task Create_Succeeds_WithDefaultStatusAvailable_WhenValid()
    {
        var libraryId = await _client.CreateLibraryAsync();
        var bookId = await _client.CreateBookAsync();

        var response = await _client.PostAsJsonAsync("/api/v1/bookcopies", new
        {
            libraryId,
            bookId,
            barcode = $"BC-{Guid.NewGuid():N}"
        });

        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        Assert.Equal(0, created.GetProperty("status").GetInt32()); // BookCopyStatus.Available == 0
    }

    [Fact]
    public async Task MultipleCopiesOfSameBook_BorrowingOneLeavesOtherAvailable()
    {
        var libraryId = await _client.CreateLibraryAsync();
        var bookId = await _client.CreateBookAsync();
        var copy1Id = await _client.CreateBookCopyAsync(libraryId, bookId);
        var copy2Id = await _client.CreateBookCopyAsync(libraryId, bookId);
        var memberId = await _client.CreateMemberAsync();

        var borrowResponse = await _client.PostAsJsonAsync("/api/v1/bookloans", new
        {
            memberId,
            bookCopyId = copy1Id,
            dueDate = DateTime.UtcNow.AddDays(14)
        });
        borrowResponse.EnsureSuccessStatusCode();

        var copy1 = await _client.GetFromJsonAsync<System.Text.Json.JsonElement>($"/api/v1/bookcopies/{copy1Id}");
        var copy2 = await _client.GetFromJsonAsync<System.Text.Json.JsonElement>($"/api/v1/bookcopies/{copy2Id}");

        Assert.Equal(1, copy1.GetProperty("status").GetInt32()); // Borrowed
        Assert.Equal(0, copy2.GetProperty("status").GetInt32()); // still Available

        var borrowCopy2Response = await _client.PostAsJsonAsync("/api/v1/bookloans", new
        {
            memberId,
            bookCopyId = copy2Id,
            dueDate = DateTime.UtcNow.AddDays(14)
        });
        Assert.Equal(HttpStatusCode.Created, borrowCopy2Response.StatusCode);
    }
}
