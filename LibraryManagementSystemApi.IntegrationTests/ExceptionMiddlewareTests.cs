using System.Net;
using System.Net.Http.Json;

namespace LibraryManagementSystemApi.IntegrationTests;

[Collection("IntegrationTests")]
public class ExceptionMiddlewareTests
{
    private readonly HttpClient _client;

    public ExceptionMiddlewareTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _client.DefaultRequestHeaders.Add("X-Api-Key", CustomWebApplicationFactory.ApiKey);
    }

    [Fact]
    public async Task UnhandledServiceException_IsTranslatedToProblemDetailsResponse()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/books", new
        {
            title = "No ISBN Book",
            author = "Test Author",
            isbn = ""
        });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        Assert.Equal(500, problem.GetProperty("status").GetInt32());
        Assert.Equal("An unexpected error occurred.", problem.GetProperty("title").GetString());
        Assert.Equal("/api/v1/books", problem.GetProperty("instance").GetString());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("detail").GetString()));
    }
}
