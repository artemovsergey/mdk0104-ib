using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Practice12.Contracts;

namespace Practice12.Tests;

public class BooksApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public BooksApiTests(ApiFactory factory) => _factory = factory;

    private static async Task<PagedResult<BookDto>> GetPage(
        HttpClient client, string url)
    {
        var page = await client.GetFromJsonAsync<PagedResult<BookDto>>(url);
        Assert.NotNull(page);
        return page;
    }

    [Fact]
    public async Task GetBooks_Default_ReturnsFirstPageById()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(client, "/api/books");

        Assert.Equal(10, page.Total);
        Assert.Equal(1, page.Page);
        Assert.Equal(10, page.PageSize);
        Assert.Equal(1, page.TotalPages);
        Assert.Equal(10, page.Items.Count);
        Assert.Equal(1, page.Items[0].Id);
        Assert.Equal(10, page.Items[^1].Id);
    }

    [Fact]
    public async Task GetBooks_OrderByTitle_SortsAscending()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(client, "/api/books?orderBy=title");

        Assert.Equal("ASP.NET Core in Action", page.Items[0].Title);
        Assert.Equal(
            page.Items.Select(book => book.Title).Order(),
            page.Items.Select(book => book.Title));
    }

    [Fact]
    public async Task GetBooks_OrderByYearDesc_UsesThenById()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(
            client, "/api/books?orderBy=year&desc=true");

        Assert.Equal(2023, page.Items[0].Year);
        var from2019 = page.Items
            .Where(book => book.Year == 2019)
            .Select(book => book.Id)
            .ToList();
        Assert.Equal(new[] { 4, 6 }, from2019);
    }

    [Fact]
    public async Task GetBooks_UnknownOrderBy_Returns400()
    {
        var client = _factory.CreateSeededClient();

        var response = await client.GetAsync("/api/books?orderBy=price");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content
            .ReadFromJsonAsync<JsonObject>();
        Assert.True(problem!["errors"]!.AsObject().ContainsKey("orderBy"));
    }

    [Fact]
    public async Task GetBooks_FilterByAuthor_IgnoresCase()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(
            client, "/api/books?author=jon%20skeet");

        Assert.Equal(1, page.Total);
        Assert.Equal("C# in Depth", page.Items[0].Title);
    }

    [Fact]
    public async Task GetBooks_FilterByYearRange_ReturnsInRange()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(
            client, "/api/books?yearFrom=2017&yearTo=2019");

        Assert.Equal(5, page.Total);
        Assert.All(
            page.Items,
            book => Assert.InRange(book.Year, 2017, 2019));
    }

    [Fact]
    public async Task GetBooks_SearchByTitle_ReturnsMatches()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(client, "/api/books?q=core");

        Assert.Equal(2, page.Total);
        Assert.All(
            page.Items,
            book => Assert.Contains(
                "Core", book.Title, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task GetBooks_SearchByAuthor_ReturnsMatches()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(client, "/api/books?q=Martin");

        Assert.Equal(2, page.Total);
        Assert.All(
            page.Items,
            book => Assert.StartsWith("Martin", book.Author));
    }

    [Fact]
    public async Task GetBooks_SecondPage_ReturnsNextSlice()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(
            client, "/api/books?page=2&pageSize=3");

        Assert.Equal(10, page.Total);
        Assert.Equal(4, page.TotalPages);
        Assert.Equal(3, page.Items.Count);
        Assert.Equal(4, page.Items[0].Id);
        Assert.Equal(6, page.Items[^1].Id);
    }

    [Fact]
    public async Task GetBooks_PageBeyondTotal_ReturnsEmptyItems()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(client, "/api/books?page=99");

        Assert.Empty(page.Items);
        Assert.Equal(10, page.Total);
        Assert.Equal(99, page.Page);
        Assert.Equal(1, page.TotalPages);
    }

    [Fact]
    public async Task GetBooks_CombinedParameters_AppliesAll()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(
            client,
            "/api/books?q=core&orderBy=year&desc=true&page=1&pageSize=1");

        Assert.Equal(2, page.Total);
        Assert.Equal(2, page.TotalPages);
        var book = Assert.Single(page.Items);
        Assert.Equal(2023, book.Year);
    }

    [Fact]
    public async Task GetBooks_EmptyResult_ReturnsZeroTotalPages()
    {
        var client = _factory.CreateSeededClient();

        var page = await GetPage(client, "/api/books?author=Nobody");

        Assert.Empty(page.Items);
        Assert.Equal(0, page.Total);
        Assert.Equal(0, page.TotalPages);
    }

    [Fact]
    public async Task GetBooks_InvalidPageSize_Returns400()
    {
        var client = _factory.CreateSeededClient();

        var response = await client.GetAsync("/api/books?pageSize=100");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content
            .ReadFromJsonAsync<JsonObject>();
        Assert.True(problem!["errors"]!.AsObject().ContainsKey("pageSize"));
    }

    [Fact]
    public async Task GetBooks_PageZero_Returns400()
    {
        var client = _factory.CreateSeededClient();

        var response = await client.GetAsync("/api/books?page=0");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetBooks_YearFromAfterYearTo_Returns400()
    {
        var client = _factory.CreateSeededClient();

        var response = await client.GetAsync(
            "/api/books?yearFrom=2020&yearTo=2010");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content
            .ReadFromJsonAsync<JsonObject>();
        Assert.True(problem!["errors"]!.AsObject().ContainsKey("yearTo"));
    }

    [Fact]
    public async Task GetBook_ExistingId_ReturnsBook()
    {
        var client = _factory.CreateSeededClient();

        var book = await client.GetFromJsonAsync<BookDto>(
            "/api/books/1");

        Assert.NotNull(book);
        Assert.Equal("CLR via C#", book.Title);
        Assert.Equal("Jeffrey Richter", book.Author);
    }

    [Fact]
    public async Task GetBook_MissingId_Returns404()
    {
        var client = _factory.CreateSeededClient();

        var response = await client.GetAsync("/api/books/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateBook_Valid_Returns201AndLocation()
    {
        var client = _factory.CreateSeededClient();
        var request = new CreateBookRequest(
            "The C# Programming Language",
            "Anders Hejlsberg", 2010, "978-0321741765");

        var response = await client.PostAsJsonAsync(
            "/api/books", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(
            "/api/books/11", response.Headers.Location!.ToString());
        var created = await response.Content
            .ReadFromJsonAsync<BookDto>();
        Assert.NotNull(created);
        Assert.Equal(11, created.Id);

        var followUp = await client.GetAsync(
            response.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, followUp.StatusCode);
    }

    [Fact]
    public async Task CreateBook_EmptyTitle_Returns400()
    {
        var client = _factory.CreateSeededClient();
        var request = new CreateBookRequest(
            "  ", "Anders Hejlsberg", 2010, null);

        var response = await client.PostAsJsonAsync(
            "/api/books", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content
            .ReadFromJsonAsync<JsonObject>();
        var errors = problem!["errors"]!.AsObject();
        Assert.True(errors.ContainsKey("title"));
    }

    [Fact]
    public async Task CreateBook_YearOutOfRange_Returns400()
    {
        var client = _factory.CreateSeededClient();
        var request = new CreateBookRequest(
            "Книга", "Автор", 3000, null);

        var response = await client.PostAsJsonAsync(
            "/api/books", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content
            .ReadFromJsonAsync<JsonObject>();
        var errors = problem!["errors"]!.AsObject();
        Assert.True(errors.ContainsKey("year"));
    }

    [Fact]
    public async Task UpdateBook_Existing_Returns204AndSaves()
    {
        var client = _factory.CreateSeededClient();
        var request = new UpdateBookRequest(
            "CLR via C# (4th edition)", "Jeffrey Richter", 2012,
            "978-0735667457");

        var response = await client.PutAsJsonAsync(
            "/api/books/1", request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var book = await client.GetFromJsonAsync<BookDto>(
            "/api/books/1");
        Assert.Equal("CLR via C# (4th edition)", book!.Title);
    }

    [Fact]
    public async Task UpdateBook_MissingId_Returns404()
    {
        var client = _factory.CreateSeededClient();
        var request = new UpdateBookRequest(
            "Книга", "Автор", 2020, null);

        var response = await client.PutAsJsonAsync(
            "/api/books/999", request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteBook_Existing_Returns204AndRemoves()
    {
        var client = _factory.CreateSeededClient();

        var response = await client.DeleteAsync("/api/books/1");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var check = await client.GetAsync("/api/books/1");
        Assert.Equal(HttpStatusCode.NotFound, check.StatusCode);
    }

    [Fact]
    public async Task DeleteBook_MissingId_Returns404()
    {
        var client = _factory.CreateSeededClient();

        var response = await client.DeleteAsync("/api/books/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
