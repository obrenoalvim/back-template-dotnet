using BackTemplate.Api.Data.Entities;

namespace BackTemplate.Api.Repositories;

public interface IBookRepository
{
    Task<List<Book>> GetAllWithAuthorsAsync(CancellationToken cancellationToken = default);

    Task<Book> AddAsync(Book book, CancellationToken cancellationToken = default);
}
