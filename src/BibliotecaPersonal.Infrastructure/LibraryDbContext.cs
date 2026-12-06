using BibliotecaPersonal.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaPersonal.Infrastructure;

public sealed class LibraryDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

    public DbSet<Game> Games => Set<Game>();
    public DbSet<Franchise> Franchises => Set<Franchise>();
    public DbSet<FranchiseGame> FranchiseGames => Set<FranchiseGame>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Platform> Platforms => Set<Platform>();
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<GameRecommendation> GameRecommendations => Set<GameRecommendation>();
    public DbSet<MusicAlbum> MusicAlbums => Set<MusicAlbum>();
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Game>()
            .HasIndex(game => new { game.UserId, game.ExternalId })
            .IsUnique()
            .HasFilter("\"ExternalId\" IS NOT NULL")
            .HasDatabaseName("IX_Games_UserId_ExternalId");
        builder.Entity<FranchiseGame>().HasKey(item => new { item.FranchiseId, item.GameId });
        builder.Entity<GameGenre>().HasKey(item => new { item.GameId, item.GenreId });
        builder.Entity<GamePlatform>().HasKey(item => new { item.GameId, item.PlatformId });

        ConfigureUserScopedMedia(builder.Entity<MusicAlbum>(), "MusicAlbums");
        ConfigureUserScopedMedia(builder.Entity<Book>(), "Books");
        builder.Entity<MusicAlbum>().HasOne(album => album.User).WithMany().HasForeignKey(album => album.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Book>().HasOne(book => book.User).WithMany().HasForeignKey(book => book.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Book>()
            .HasIndex(book => new { book.UserId, book.Isbn })
            .IsUnique()
            .HasFilter("\"Isbn\" IS NOT NULL")
            .HasDatabaseName("IX_Books_UserId_Isbn");

        builder.Entity<Game>().HasOne(game => game.User).WithMany().HasForeignKey(game => game.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Collection>().HasOne(item => item.User).WithMany().HasForeignKey(item => item.UserId).OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureUserScopedMedia<TEntity>(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TEntity> entity, string tableName)
        where TEntity : class
    {
        entity.HasIndex("UserId", "ExternalId")
            .IsUnique()
            .HasFilter("\"ExternalId\" IS NOT NULL")
            .HasDatabaseName($"IX_{tableName}_UserId_ExternalId");
    }
}
