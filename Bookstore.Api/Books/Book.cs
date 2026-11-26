namespace Bookstore.Api.Books;

/// <summary>A book in the catalog.</summary>
public sealed record Book(Guid Id, string Title, string Author, string Isbn);