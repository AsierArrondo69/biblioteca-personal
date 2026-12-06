using BibliotecaPersonal.Application;
using BibliotecaPersonal.Domain;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaPersonal.Infrastructure;

public sealed class EfGameLibraryService(LibraryDbContext dbContext) : IGameLibraryService
{
    public async Task<IReadOnlyList<Game>> GetLibraryAsync(Guid userId, CancellationToken cancellationToken = default)
        => await dbContext.Games.AsNoTracking().Where(game => game.UserId == userId).OrderBy(game => game.Title).ToListAsync(cancellationToken);

    public async Task<Game?> GetByIdAsync(Guid gameId, Guid userId, CancellationToken cancellationToken = default)
        => await dbContext.Games.AsNoTracking()
            .FirstOrDefaultAsync(game => game.Id == gameId && game.UserId == userId, cancellationToken);

    public async Task<Game> AddAsync(Game game, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(game.ExternalId) &&
            await dbContext.Games.AnyAsync(item => item.ExternalId == game.ExternalId && item.UserId == game.UserId, cancellationToken))
            throw new InvalidOperationException("El juego ya existe en la biblioteca.");

        dbContext.Games.Add(game);
        await dbContext.SaveChangesAsync(cancellationToken);
        return game;
    }

    public async Task<bool> UpdateAsync(Game game, CancellationToken cancellationToken = default)
    {
        Game? existing = await dbContext.Games.FirstOrDefaultAsync(
            item => item.Id == game.Id && item.UserId == game.UserId, cancellationToken);
        if (existing is null)
            return false;

        if (!string.IsNullOrWhiteSpace(game.ExternalId) &&
            await dbContext.Games.AnyAsync(item => item.Id != game.Id && item.ExternalId == game.ExternalId && item.UserId == game.UserId, cancellationToken))
            throw new InvalidOperationException("El juego ya existe en la biblioteca.");

        existing.Title = game.Title;
        existing.ExternalId = game.ExternalId;
        existing.CoverUrl = game.CoverUrl;
        existing.ManualCoverUrl = game.ManualCoverUrl;
        existing.Developer = game.Developer;
        existing.Publisher = game.Publisher;
        existing.Description = game.Description;
        existing.ReleaseDate = game.ReleaseDate;
        existing.Status = game.Status;
        existing.Ownership = game.Ownership;
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid gameId, Guid userId, CancellationToken cancellationToken = default)
    {
        Game? game = await dbContext.Games.FirstOrDefaultAsync(
            item => item.Id == gameId && item.UserId == userId, cancellationToken);
        if (game is null)
            return false;

        dbContext.Games.Remove(game);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<Game>> GetRecommendationsAsync(Guid gameId, Guid userId, CancellationToken cancellationToken = default)
    {
        Game? source = await dbContext.Games.AsNoTracking()
            .Include(game => game.Genres).ThenInclude(item => item.Genre)
            .Include(game => game.Platforms).ThenInclude(item => item.Platform)
            .Include(game => game.FranchiseGames).ThenInclude(item => item.Franchise)
            .FirstOrDefaultAsync(game => game.Id == gameId && game.UserId == userId, cancellationToken);

        if (source is null) return [];

        HashSet<Guid> franchiseIds = source.FranchiseGames.Select(item => item.FranchiseId).ToHashSet();
        HashSet<Guid> genreIds = source.Genres.Select(item => item.GenreId).ToHashSet();

        return await dbContext.Games.AsNoTracking()
            .Include(game => game.FranchiseGames)
            .Include(game => game.Genres)
            .Include(game => game.Platforms)
            .Where(game => game.UserId == userId)
            .Where(game => game.Id != source.Id)
            .OrderByDescending(game => game.FranchiseGames.Any(item => franchiseIds.Contains(item.FranchiseId)))
            .ThenByDescending(game => game.Genres.Any(item => genreIds.Contains(item.GenreId)))
            .Take(10)
            .ToListAsync(cancellationToken);
    }
}
