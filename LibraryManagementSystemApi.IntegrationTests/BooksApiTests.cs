using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace LibraryManagementSystemApi.IntegrationTests;

[Collection("IntegrationTests")]
public class BooksApiTests
{
    private readonly HttpClient _client;

    public BooksApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-Api-Key", CustomWebApplicationFactory.ApiKey);
    }

    [Fact]
    public async Task CreateAndGetBook_ReturnsCreatedBook()
    {
        var createDto = new
        {
            title = "Integration Test Book",
            author = "Test Author",
            isbn = Guid.NewGuid().ToString("N")[..13]
        };

        var createResponse = await _client.PostAsJsonAsync("/api/v1/books", createDto);
        createResponse.EnsureSuccessStatusCode();

        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetId();

        var getResponse = await _client.GetAsync($"/api/v1/books/{id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var fetched = await getResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(createDto.title, fetched.GetProperty("title").GetString());
    }

    [Fact]
    public async Task FullLifecycle_CreateUpdateDeleteThenGetReturns404_AndExcludedFromGetAll()
    {
        var isbn = Guid.NewGuid().ToString("N")[..13];
        var id = await _client.CreateBookAsync(title: "Lifecycle Book", isbn: isbn);

        var updateResponse = await _client.PutAsJsonAsync($"/api/v1/books/{id}", new
        {
            title = "Lifecycle Book (Updated)",
            author = "Updated Author",
            isbn
        });
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var getAfterUpdate = await _client.GetAsync($"/api/v1/books/{id}");
        var updated = await getAfterUpdate.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Lifecycle Book (Updated)", updated.GetProperty("title").GetString());

        var deleteResponse = await _client.DeleteAsync($"/api/v1/books/{id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getAfterDelete = await _client.GetAsync($"/api/v1/books/{id}");
        Assert.Equal(HttpStatusCode.NotFound, getAfterDelete.StatusCode);

        var allBooks = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/books?title=Lifecycle Book&pageSize=100");
        var items = allBooks.GetProperty("items").EnumerateArray();
        Assert.DoesNotContain(items, b => b.GetId() == id);
    }

    [Fact]
    public async Task FilteredUniqueIsbn_AllowsReuseOfIsbnAfterSoftDelete()
    {
        var isbn = Guid.NewGuid().ToString("N")[..13];

        var firstId = await _client.CreateBookAsync(title: "Original Edition", isbn: isbn);

        var duplicateResponse = await _client.PostAsJsonAsync("/api/v1/books", new
        {
            title = "Duplicate Edition",
            author = "Someone Else",
            isbn
        });
        Assert.False(duplicateResponse.IsSuccessStatusCode, "Creating a second book with the same ISBN while the first is active should fail.");

        var deleteResponse = await _client.DeleteAsync($"/api/v1/books/{firstId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var secondCreateResponse = await _client.PostAsJsonAsync("/api/v1/books", new
        {
            title = "New Edition",
            author = "Someone Else",
            isbn
        });
        Assert.True(secondCreateResponse.IsSuccessStatusCode, "Creating a book with a previously used (now soft-deleted) ISBN should succeed.");
    }
}
