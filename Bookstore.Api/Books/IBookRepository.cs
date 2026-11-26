namespace Bookstore.Api.Books;

/// <summary>Reads books from some data source. Endpoints depend on this, not on a concrete store.</summary>
public interface IBookRepository
{
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken);

    Task<Book?> FindByIdAsync(Guid id, CancellationToken cancellationToken);
}