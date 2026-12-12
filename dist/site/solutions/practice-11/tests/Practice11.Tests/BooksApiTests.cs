using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Practice11.Contracts;

namespace Practice11.Tests;

public class BooksApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public BooksApiTests(ApiFactory factory) => _factory = factory;

    [Fact]
    public async Task GetBooks_ReturnsSeededBooks()
    {
        var client = _factory.CreateSeededClient();

        var books = await client.GetFromJsonAsync<List<BookDto>>(
            "/api/books");

        Assert.NotNull(books);
        Assert.Equal(3, books.Count);
        Assert.Equal("CLR via C#", books[0].Title);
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
            "/api/books/4", response.Headers.Location!.ToString());
        var created = await response.Content
            .ReadFromJsonAsync<BookDto>();
        Assert.NotNull(created);
        Assert.Equal(4, created.Id);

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
