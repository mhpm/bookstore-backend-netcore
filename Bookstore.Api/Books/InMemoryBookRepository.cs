namespace Bookstore.Api.Books;

/// <summary>Temporary store. It will be replaced by an Entity Framework Core implementation.</summary>
public sealed class InMemoryBookRepository : IBookRepository
{
    private static readonly Book[] Books =
    [
        new(Guid.Parse("48c1efcc-9ac4-4272-89f1-d43d209b0b04"), "The Midnight Library", "Matt Haig", "9780525559474"),
        new(Guid.Parse("72b2bb4d-5987-41ab-9df5-b4ca4af7def1"), "The House in the Cerulean Sea", "TJ Klune", "9781250217288"),
        new(Guid.Parse("00baf18e-4855-4e6a-bf31-b9a6e7a90df8"), "Project Hail Mary", "Andy Weir", "9780593135204"),
        new(Guid.Parse("d43d1a7e-8d1b-4d03-b1fb-3501d97bbc4f"), "The Martian", "Andy Weir", "9780553418026"),
        new(Guid.Parse("8e2d8f80-dc2b-431d-8320-ef4de5677368"), "Klara and the Sun", "Kazuo Ishiguro", "9780593318171"),
        new(Guid.Parse("41ae3168-609c-4a71-a49a-de18e84c59a2"), "Piranesi", "Susanna Clarke", "9781635575637"),
        new(Guid.Parse("7758e5fa-4251-4a7e-b711-97e8ef13262c"), "Circe", "Madeline Miller", "9780316556347"),
        new(Guid.Parse("efb900f3-cbbd-4528-8f4c-68b3a184e7f5"), "A Psalm for the Wild-Built", "Becky Chambers", "9781250236210"),
    ];

    public Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Book>>(Books);

    public Task<Book?> FindByIdAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(Books.FirstOrDefault(book => book.Id == id));
}