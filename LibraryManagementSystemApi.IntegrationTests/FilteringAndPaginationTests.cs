using System.Net.Http.Json;
using System.Text.Json;

namespace LibraryManagementSystemApi.IntegrationTests;

[Collection("IntegrationTests")]
public class FilteringAndPaginationTests
{
    private readonly HttpClient _client;

    public FilteringAndPaginationTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-Api-Key", CustomWebApplicationFactory.ApiKey);
    }

    [Fact]
    public async Task Books_Pagination_ReturnsCorrectMetadata()
    {
        // Use a unique tag so this test's assertions aren't affected by rows other tests create in the shared database.
        var tag = Guid.NewGuid().ToString("N")[..8];
        await _client.CreateBookAsync(title: $"{tag} Book A");
        await _client.CreateBookAsync(title: $"{tag} Book B");
        await _client.CreateBookAsync(title: $"{tag} Book C");

        var page1 = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/books?title={tag}&page=1&pageSize=2");
        Assert.Equal(3, page1.GetProperty("totalCount").GetInt32());
        Assert.Equal(2, page1.GetProperty("totalPages").GetInt32());
        Assert.Equal(2, page1.GetProperty("items").GetArrayLength());

        var page2 = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/books?title={tag}&page=2&pageSize=2");
        Assert.Single(page2.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task Books_MultipleFilters_CombineWithAnd()
    {
        var tag = Guid.NewGuid().ToString("N")[..8];
        await _client.CreateBookAsync(title: $"{tag} Match", isbn: Guid.NewGuid().ToString("N")[..13]);
        var isbnForNonMatch = Guid.NewGuid().ToString("N")[..13];
        await _client.CreateBookAsync(title: $"{tag} NoMatch", isbn: isbnForNonMatch);

        var result = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/books?title={tag}&isbn={isbnForNonMatch}");

        Assert.Equal(1, result.GetProperty("totalCount").GetInt32());
        var items = result.GetProperty("items").EnumerateArray().ToList();
        Assert.Single(items);
        Assert.Equal(isbnForNonMatch, items[0].GetProperty("isbn").GetString());
    }

    [Fact]
    public async Task BookCopies_FilterByStatus_ReturnsOnlyMatchingStatus()
    {
        var libraryId = await _client.CreateLibraryAsync();
        var bookId = await _client.CreateBookAsync();
        var availableCopyId = await _client.CreateBookCopyAsync(libraryId, bookId);
        var borrowedCopyId = await _client.CreateBookCopyAsync(libraryId, bookId);
        var memberId = await _client.CreateMemberAsync();

        await _client.PostAndReadAsync("/api/v1/bookloans", new { memberId, bookCopyId = borrowedCopyId, dueDate = DateTime.UtcNow.AddDays(14) });

        var availableResults = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/bookcopies?libraryId={libraryId}&bookId={bookId}&status=Available");
        var availableIds = availableResults.GetProperty("items").EnumerateArray().Select(i => i.GetId()).ToList();

        Assert.Contains(availableCopyId, availableIds);
        Assert.DoesNotContain(borrowedCopyId, availableIds);
    }

    [Fact]
    public async Task BookLoans_FilterByIsReturned_ReturnsOnlyMatchingLoans()
    {
        var libraryId = await _client.CreateLibraryAsync();
        var bookId = await _client.CreateBookAsync();
        var openCopyId = await _client.CreateBookCopyAsync(libraryId, bookId);
        var returnedCopyId = await _client.CreateBookCopyAsync(libraryId, bookId);
        var memberId = await _client.CreateMemberAsync();

        var openLoan = await _client.PostAndReadAsync("/api/v1/bookloans", new { memberId, bookCopyId = openCopyId, dueDate = DateTime.UtcNow.AddDays(14) });
        var returnedLoan = await _client.PostAndReadAsync("/api/v1/bookloans", new { memberId, bookCopyId = returnedCopyId, dueDate = DateTime.UtcNow.AddDays(14) });
        await _client.PutAsync($"/api/v1/bookloans/{returnedLoan.GetId()}/return", null);

        var openResults = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/bookloans?memberId={memberId}&isReturned=false");
        var openIds = openResults.GetProperty("items").EnumerateArray().Select(i => i.GetId()).ToList();

        Assert.Contains(openLoan.GetId(), openIds);
        Assert.DoesNotContain(returnedLoan.GetId(), openIds);
    }
}
