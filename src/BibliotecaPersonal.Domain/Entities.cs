namespace BibliotecaPersonal.Domain;

public enum GameStatus { Pending, Playing, Completed, Abandoned, OneHundredPercent }
public enum GameOwnership { Owned, Wishlist }

public sealed class ApplicationUser : Microsoft.AspNetCore.Identity.IdentityUser<Guid>
{
    public string? DisplayName { get; set; }
}

public sealed class Game
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ExternalId { get; set; }
    public string? CoverUrl { get; set; }
    public string? ManualCoverUrl { get; set; }
    public string? Developer { get; set; }
    public string? Publisher { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset? ReleaseDate { get; set; }
    public GameStatus Status { get; set; } = GameStatus.Pending;
    public GameOwnership Ownership { get; set; } = GameOwnership.Owned;
    public Guid UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public ICollection<FranchiseGame> FranchiseGames { get; set; } = [];
    public ICollection<GameGenre> Genres { get; set; } = [];
    public ICollection<GamePlatform> Platforms { get; set; } = [];
}

public sealed class Franchise
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<FranchiseGame> Games { get; set; } = [];
}

public sealed class FranchiseGame
{
    public Guid FranchiseId { get; set; }
    public Franchise? Franchise { get; set; }
    public Guid GameId { get; set; }
    public Game? Game { get; set; }
    public int Position { get; set; }
}

public sealed class Genre
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<GameGenre> Games { get; set; } = [];
}

public sealed class GameGenre
{
    public Guid GameId { get; set; }
    public Game? Game { get; set; }
    public Guid GenreId { get; set; }
    public Genre? Genre { get; set; }
}

public sealed class Platform
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<GamePlatform> Games { get; set; } = [];
}

public sealed class GamePlatform
{
    public Guid GameId { get; set; }
    public Game? Game { get; set; }
    public Guid PlatformId { get; set; }
    public Platform? Platform { get; set; }
}

public sealed class Collection
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid UserId { get; set; }
    public ApplicationUser? User { get; set; }
}

public sealed class GameRecommendation
{
    public Guid Id { get; set; }
    public Guid SourceGameId { get; set; }
    public Guid RecommendedGameId { get; set; }
    public int Priority { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public enum MediaStatus { Planned, InProgress, Completed, Abandoned }
public enum MediaOwnership { Owned, Wishlist, Borrowed }

public sealed class MusicAlbum
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Artist { get; set; } = string.Empty;
    public string? ExternalId { get; set; }
    public string? Label { get; set; }
    public string? Format { get; set; }
    public string? Country { get; set; }
    public int? TrackCount { get; set; }
    public DateTimeOffset? ReleaseDate { get; set; }
    public string? CoverUrl { get; set; }
    public string? Description { get; set; }
    public MediaStatus Status { get; set; } = MediaStatus.Planned;
    public MediaOwnership Ownership { get; set; } = MediaOwnership.Owned;
    public Guid UserId { get; set; }
    public ApplicationUser? User { get; set; }
}

public sealed class Book
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? ExternalId { get; set; }
    public string? Isbn { get; set; }
    public string? Publisher { get; set; }
    public string? Language { get; set; }
    public int? PageCount { get; set; }
    public DateTimeOffset? PublicationDate { get; set; }
    public string? CoverUrl { get; set; }
    public string? Description { get; set; }
    public MediaStatus Status { get; set; } = MediaStatus.Planned;
    public MediaOwnership Ownership { get; set; } = MediaOwnership.Owned;
    public Guid UserId { get; set; }
    public ApplicationUser? User { get; set; }
}
