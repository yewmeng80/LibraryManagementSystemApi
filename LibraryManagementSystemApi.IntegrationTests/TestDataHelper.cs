using System.Net.Http.Json;
using System.Text.Json;

namespace LibraryManagementSystemApi.IntegrationTests;

internal static class TestDataHelper
{
    public static async Task<JsonElement> PostAndReadAsync(this HttpClient client, string url, object body)
    {
        var response = await client.PostAsJsonAsync(url, body);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }

    public static Guid GetId(this JsonElement element) => element.GetProperty("id").GetGuid();

    public static async Task<Guid> CreateLibraryAsync(this HttpClient client, string? name = null)
    {
        var body = new { name = name ?? $"Library {Guid.NewGuid():N}", address = "1 Main St", phone = "555-0100" };
        var created = await client.PostAndReadAsync("/api/v1/libraries", body);
        return created.GetId();
    }

    public static async Task<Guid> CreateBookAsync(this HttpClient client, string? title = null, string? isbn = null)
    {
        var body = new
        {
            title = title ?? $"Book {Guid.NewGuid():N}",
            author = "Test Author",
            isbn = isbn ?? Guid.NewGuid().ToString("N")[..13]
        };
        var created = await client.PostAndReadAsync("/api/v1/books", body);
        return created.GetId();
    }

    public static async Task<Guid> CreateMemberAsync(this HttpClient client, string? membershipNo = null)
    {
        var body = new
        {
            fullName = "Test Member",
            email = $"{Guid.NewGuid():N}@example.com",
            membershipNo = membershipNo ?? Guid.NewGuid().ToString("N")[..10]
        };
        var created = await client.PostAndReadAsync("/api/v1/members", body);
        return created.GetId();
    }

    public static async Task<Guid> CreateBookCopyAsync(this HttpClient client, Guid libraryId, Guid bookId, string? barcode = null)
    {
        var body = new { libraryId, bookId, barcode = barcode ?? $"BC-{Guid.NewGuid():N}" };
        var created = await client.PostAndReadAsync("/api/v1/bookcopies", body);
        return created.GetId();
    }
}
