using Microsoft.AspNetCore.Http.HttpResults;

namespace Bookstore.Api.Books;

public static class BookEndpoints
{
    public static IEndpointRouteBuilder MapBookEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/books").WithTags("Books");

        group.MapGet("/", GetBooks).WithName("GetBooks");
        group.MapGet("/{id:guid}", GetBookById).WithName("GetBookById");

        return app;
    }

    private static async Task<Ok<IReadOnlyList<Book>>> GetBooks(
        IBookRepository books,
        CancellationToken cancellationToken)
    {
        return TypedResults.Ok(await books.GetAllAsync(cancellationToken));
    }

    private static async Task<Results<Ok<Book>, NotFound>> GetBookById(
        Guid id,
        IBookRepository books,
        CancellationToken cancellationToken)
    {
        return await books.FindByIdAsync(id, cancellationToken) is { } book
            ? TypedResults.Ok(book)
            : TypedResults.NotFound();
    }
}