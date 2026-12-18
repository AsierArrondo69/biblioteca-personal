using BibliotecaPersonal.Domain;
using BibliotecaPersonal.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BibliotecaPersonal.Infrastructure.Tests;

[TestClass]
[TestCategory("LocalDb")]
public sealed class LibraryDbContextLocalDbTests
{
    [TestMethod]
    public async Task InitialMigrationAppliesToSqlServerLocalDb()
    {
        await using LocalDbDatabase database = await LocalDbDatabase.CreateAsync();

        IEnumerable<string> pendingMigrations = await database.Context.Database.GetPendingMigrationsAsync();

        Assert.IsFalse(pendingMigrations.Any(), "The initial SQL Server migration should be applied.");
    }

    [TestMethod]
    public async Task MultipleBooksWithoutIsbnCanCoexist()
    {
        await using LocalDbDatabase database = await LocalDbDatabase.CreateAsync();
        Guid userId = await database.CreateUserAsync();

        database.Context.Books.AddRange(
            new Book { Title = "Book One", Author = "Author", UserId = userId },
            new Book { Title = "Book Two", Author = "Author", UserId = userId });

        await database.Context.SaveChangesAsync();

        Assert.AreEqual(2, await database.Context.Books.CountAsync());
    }

    [TestMethod]
    public async Task MultipleAlbumsWithoutExternalIdCanCoexist()
    {
        await using LocalDbDatabase database = await LocalDbDatabase.CreateAsync();
        Guid userId = await database.CreateUserAsync();

        database.Context.MusicAlbums.AddRange(
            new MusicAlbum { Title = "Album One", Artist = "Artist", UserId = userId },
            new MusicAlbum { Title = "Album Two", Artist = "Artist", UserId = userId });

        await database.Context.SaveChangesAsync();

        Assert.AreEqual(2, await database.Context.MusicAlbums.CountAsync());
    }

    [TestMethod]
    public async Task MultipleGamesWithoutExternalIdCanCoexist()
    {
        await using LocalDbDatabase database = await LocalDbDatabase.CreateAsync();
        Guid userId = await database.CreateUserAsync();

        database.Context.Games.AddRange(
            new Game { Title = "Game One", UserId = userId },
            new Game { Title = "Game Two", UserId = userId });

        await database.Context.SaveChangesAsync();

        Assert.AreEqual(2, await database.Context.Games.CountAsync());
    }

    [TestMethod]
    public async Task DuplicateIsbnForSameUserFails()
    {
        await using LocalDbDatabase database = await LocalDbDatabase.CreateAsync();
        Guid userId = await database.CreateUserAsync();
        database.Context.Books.Add(new Book { Title = "First Book", Author = "Author", Isbn = "9781234567890", UserId = userId });
        await database.Context.SaveChangesAsync();

        database.Context.Books.Add(new Book { Title = "Second Book", Author = "Author", Isbn = "9781234567890", UserId = userId });

        await Assert.ThrowsExceptionAsync<DbUpdateException>(async () => await database.Context.SaveChangesAsync());
    }

    private sealed class LocalDbDatabase : IAsyncDisposable
    {
        private LocalDbDatabase(LibraryDbContext context)
        {
            Context = context;
        }

        public LibraryDbContext Context { get; }

        public static async Task<LocalDbDatabase> CreateAsync()
        {
            if (!OperatingSystem.IsWindows())
            {
                Assert.Inconclusive("SQL Server LocalDB is available only on Windows.");
            }

            SqlConnectionStringBuilder connectionStringBuilder = new()
            {
                DataSource = @"(localdb)\MSSQLLocalDB",
                InitialCatalog = "master",
                IntegratedSecurity = true,
                TrustServerCertificate = true,
                ConnectTimeout = 5
            };

            await using (SqlConnection connection = new(connectionStringBuilder.ConnectionString))
            {
                try
                {
                    await connection.OpenAsync();
                }
                catch (SqlException exception)
                {
                    Assert.Inconclusive($"Could not connect to SQL Server LocalDB. Install/start MSSQLLocalDB and retry. Details: {exception.Message}");
                }
                catch (PlatformNotSupportedException exception)
                {
                    Assert.Inconclusive($"SQL Server LocalDB is unavailable on this platform. Details: {exception.Message}");
                }
            }

            string databaseName = $"BibliotecaPersonalTests_{Guid.NewGuid():N}";
            connectionStringBuilder.InitialCatalog = databaseName;
            DbContextOptions<LibraryDbContext> options = new DbContextOptionsBuilder<LibraryDbContext>()
                .UseSqlServer(connectionStringBuilder.ConnectionString)
                .Options;
            LibraryDbContext context = new(options);

            try
            {
                await context.Database.MigrateAsync();
                return new LocalDbDatabase(context);
            }
            catch
            {
                await context.Database.EnsureDeletedAsync();
                await context.DisposeAsync();
                throw;
            }
        }

        public async Task<Guid> CreateUserAsync()
        {
            Guid userId = Guid.NewGuid();
            ApplicationUser user = new()
            {
                Id = userId,
                UserName = $"test-{userId:N}",
                NormalizedUserName = $"TEST-{userId:N}"
            };
            Context.Users.Add(user);
            await Context.SaveChangesAsync();
            return userId;
        }

        public async ValueTask DisposeAsync()
        {
            await Context.Database.EnsureDeletedAsync();
            await Context.DisposeAsync();
        }
    }
}
