using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace LibraryManagementSystemApi.IntegrationTests;

[Collection("IntegrationTests")]
public class BookLoansApiTests
{
    private readonly HttpClient _client;

    public BookLoansApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-Api-Key", CustomWebApplicationFactory.ApiKey);
    }

    [Fact]
    public async Task BorrowThenReturn_FlipsBookCopyStatusCorrectly_AndRejectsInvalidTransitions()
    {
        var libraryId = await _client.CreateLibraryAsync();
        var bookId = await _client.CreateBookAsync();
        var copyId = await _client.CreateBookCopyAsync(libraryId, bookId);
        var memberId = await _client.CreateMemberAsync();

        // Borrow
        var borrowResponse = await _client.PostAsJsonAsync("/api/v1/bookloans", new
        {
            memberId,
            bookCopyId = copyId,
            dueDate = DateTime.UtcNow.AddDays(14)
        });
        Assert.Equal(HttpStatusCode.Created, borrowResponse.StatusCode);
        var loan = await borrowResponse.Content.ReadFromJsonAsync<JsonElement>();
        var loanId = loan.GetId();
        Assert.True(loan.GetProperty("returnedAtUtc").ValueKind == JsonValueKind.Null);

        var copyAfterBorrow = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/bookcopies/{copyId}");
        Assert.Equal(1, copyAfterBorrow.GetProperty("status").GetInt32()); // Borrowed

        // Borrowing the same copy again should fail
        var secondBorrowResponse = await _client.PostAsJsonAsync("/api/v1/bookloans", new
        {
            memberId,
            bookCopyId = copyId,
            dueDate = DateTime.UtcNow.AddDays(14)
        });
        Assert.False(secondBorrowResponse.IsSuccessStatusCode);

        // Return
        var returnResponse = await _client.PutAsync($"/api/v1/bookloans/{loanId}/return", null);
        Assert.Equal(HttpStatusCode.NoContent, returnResponse.StatusCode);

        var copyAfterReturn = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/bookcopies/{copyId}");
        Assert.Equal(0, copyAfterReturn.GetProperty("status").GetInt32()); // Available

        var loanAfterReturn = await _client.GetFromJsonAsync<JsonElement>($"/api/v1/bookloans/{loanId}");
        Assert.NotEqual(JsonValueKind.Null, loanAfterReturn.GetProperty("returnedAtUtc").ValueKind);

        // Returning again should fail
        var secondReturnResponse = await _client.PutAsync($"/api/v1/bookloans/{loanId}/return", null);
        Assert.False(secondReturnResponse.IsSuccessStatusCode);
    }
}
