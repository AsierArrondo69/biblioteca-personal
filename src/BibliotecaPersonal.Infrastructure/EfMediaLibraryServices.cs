using BibliotecaPersonal.Application;
using BibliotecaPersonal.Domain;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaPersonal.Infrastructure;

public sealed class EfMusicAlbumLibraryService(LibraryDbContext dbContext) : IMusicAlbumLibraryService
{
    public async Task<IReadOnlyList<MusicAlbum>> GetLibraryAsync(Guid userId, CancellationToken cancellationToken = default)
        => await dbContext.MusicAlbums.AsNoTracking().Where(album => album.UserId == userId).OrderBy(album => album.Title).ToListAsync(cancellationToken);

    public async Task<MusicAlbum?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
        => await dbContext.MusicAlbums.AsNoTracking().FirstOrDefaultAsync(album => album.Id == id && album.UserId == userId, cancellationToken);

    public async Task<MusicAlbum> AddAsync(MusicAlbum album, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(album.ExternalId) &&
            await dbContext.MusicAlbums.AnyAsync(item => item.UserId == album.UserId && item.ExternalId == album.ExternalId, cancellationToken))
            throw new InvalidOperationException("El disco ya existe en tu biblioteca.");

        dbContext.MusicAlbums.Add(album);
        await dbContext.SaveChangesAsync(cancellationToken);
        return album;
    }

    public async Task<bool> UpdateAsync(MusicAlbum album, CancellationToken cancellationToken = default)
    {
        MusicAlbum? existing = await dbContext.MusicAlbums.FirstOrDefaultAsync(item => item.Id == album.Id && item.UserId == album.UserId, cancellationToken);
        if (existing is null) return false;
        if (!string.IsNullOrWhiteSpace(album.ExternalId) && await dbContext.MusicAlbums.AnyAsync(item => item.Id != album.Id && item.UserId == album.UserId && item.ExternalId == album.ExternalId, cancellationToken))
            throw new InvalidOperationException("El disco ya existe en tu biblioteca.");

        existing.Title = album.Title;
        existing.Artist = album.Artist;
        existing.ExternalId = album.ExternalId;
        existing.Label = album.Label;
        existing.Format = album.Format;
        existing.Country = album.Country;
        existing.TrackCount = album.TrackCount;
        existing.ReleaseDate = album.ReleaseDate;
        existing.CoverUrl = album.CoverUrl;
        existing.Description = album.Description;
        existing.Status = album.Status;
        existing.Ownership = album.Ownership;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        MusicAlbum? album = await dbContext.MusicAlbums.FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);
        if (album is null) return false;
        dbContext.MusicAlbums.Remove(album);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}

public sealed class EfBookLibraryService(LibraryDbContext dbContext) : IBookLibraryService
{
    public async Task<IReadOnlyList<Book>> GetLibraryAsync(Guid userId, CancellationToken cancellationToken = default)
        => await dbContext.Books.AsNoTracking().Where(book => book.UserId == userId).OrderBy(book => book.Title).ToListAsync(cancellationToken);

    public async Task<Book?> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
        => await dbContext.Books.AsNoTracking().FirstOrDefaultAsync(book => book.Id == id && book.UserId == userId, cancellationToken);

    public async Task<Book> AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        await EnsureUniqueAsync(book, cancellationToken);
        dbContext.Books.Add(book);
        await dbContext.SaveChangesAsync(cancellationToken);
        return book;
    }

    public async Task<bool> UpdateAsync(Book book, CancellationToken cancellationToken = default)
    {
        Book? existing = await dbContext.Books.FirstOrDefaultAsync(item => item.Id == book.Id && item.UserId == book.UserId, cancellationToken);
        if (existing is null) return false;
        await EnsureUniqueAsync(book, cancellationToken);

        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.ExternalId = book.ExternalId;
        existing.Isbn = book.Isbn;
        existing.Publisher = book.Publisher;
        existing.Language = book.Language;
        existing.PageCount = book.PageCount;
        existing.PublicationDate = book.PublicationDate;
        existing.CoverUrl = book.CoverUrl;
        existing.Description = book.Description;
        existing.Status = book.Status;
        existing.Ownership = book.Ownership;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken cancellationToken = default)
    {
        Book? book = await dbContext.Books.FirstOrDefaultAsync(item => item.Id == id && item.UserId == userId, cancellationToken);
        if (book is null) return false;
        dbContext.Books.Remove(book);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task EnsureUniqueAsync(Book book, CancellationToken cancellationToken)
    {
        book.Isbn = NormalizeIsbn(book.Isbn);
        if (!string.IsNullOrWhiteSpace(book.ExternalId) && await dbContext.Books.AnyAsync(item => item.Id != book.Id && item.UserId == book.UserId && item.ExternalId == book.ExternalId, cancellationToken))
            throw new InvalidOperationException("El libro ya existe en tu biblioteca.");
        if (!string.IsNullOrWhiteSpace(book.Isbn) && await dbContext.Books.AnyAsync(item => item.Id != book.Id && item.UserId == book.UserId && item.Isbn == book.Isbn, cancellationToken))
            throw new InvalidOperationException("Ya tienes un libro con ese ISBN.");
    }

    private static string? NormalizeIsbn(string? isbn)
        => string.IsNullOrWhiteSpace(isbn) ? null : string.Concat(isbn.Where(character => !char.IsWhiteSpace(character) && character != '-')).ToUpperInvariant();
}
