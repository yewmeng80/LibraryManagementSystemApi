using System.Net;

namespace LibraryManagementSystemApi.IntegrationTests;

[Collection("IntegrationTests")]
public class AuthenticationTests(CustomWebApplicationFactory factory)
{
    [Fact]
    public async Task GetBooks_WithoutApiKey_Returns401()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/v1/books");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetBooks_WithWrongApiKey_Returns401()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Api-Key", "wrong-key");

        var response = await client.GetAsync("/api/v1/books");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetBooks_WithCorrectApiKey_Returns200()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Api-Key", CustomWebApplicationFactory.ApiKey);

        var response = await client.GetAsync("/api/v1/books");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
