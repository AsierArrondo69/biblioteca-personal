using BibliotecaPersonal.Domain;

namespace BibliotecaPersonal.Application;

public interface IGameLibraryService
{
    Task<IReadOnlyList<Game>> GetLibraryAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Game?> GetByIdAsync(Guid gameId, Guid userId, CancellationToken cancellationToken = default);
    Task<Game> AddAsync(Game game, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Game game, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid gameId, Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Game>> GetRecommendationsAsync(Guid gameId, Guid userId, CancellationToken cancellationToken = default);
}

public interface IMusicAlbumLibraryService
{
    Task<IReadOnlyList<MusicAlbum>> GetLibraryAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<MusicAlbum?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task<MusicAlbum> AddAsync(MusicAlbum album, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(MusicAlbum album, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
}

public interface IBookLibraryService
{
    Task<IReadOnlyList<Book>> GetLibraryAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Book?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
    Task<Book> AddAsync(Book book, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Book book, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default);
}
