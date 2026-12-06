using BibliotecaPersonal.Domain;
using BibliotecaPersonal.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaPersonal.Infrastructure;

public static class DevelopmentDataSeeder
{
    public static readonly Guid DemoUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static async Task SeedAsync(LibraryDbContext dbContext, CancellationToken cancellationToken = default)
    {
        if (!await dbContext.Users.AnyAsync(user => user.Id == DemoUserId, cancellationToken))
        {
            dbContext.Users.Add(new ApplicationUser
            {
                Id = DemoUserId,
                UserName = "demo@bibliotecajuegos.local",
                NormalizedUserName = "DEMO@BIBLIOTECAJUEGOS.LOCAL",
                Email = "demo@bibliotecajuegos.local",
                NormalizedEmail = "DEMO@BIBLIOTECAJUEGOS.LOCAL",
                EmailConfirmed = true,
                DisplayName = "Usuario de demostración",
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            });
        }

        if (!await dbContext.Games.AnyAsync(game => game.UserId == DemoUserId, cancellationToken))
        {
            dbContext.Games.AddRange(
                new Game
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222221"),
                    Title = "Hades",
                    ExternalId = "demo-hades",
                    Developer = "Supergiant Games",
                    Description = "Roguelike de acción ambientado en el inframundo griego.",
                    ReleaseDate = new DateTimeOffset(2020, 9, 17, 0, 0, 0, TimeSpan.Zero),
                    Status = GameStatus.Completed,
                    Ownership = GameOwnership.Owned,
                    UserId = DemoUserId
                },
                new Game
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Title = "The Legend of Zelda: Tears of the Kingdom",
                    ExternalId = "demo-zelda-totk",
                    Developer = "Nintendo",
                    Description = "Aventura de mundo abierto en Hyrule.",
                    ReleaseDate = new DateTimeOffset(2023, 5, 12, 0, 0, 0, TimeSpan.Zero),
                    Status = GameStatus.Playing,
                    Ownership = GameOwnership.Wishlist,
                    UserId = DemoUserId
                },
                new Game
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222223"),
                    Title = "Mass Effect Legendary Edition",
                    ExternalId = "demo-mass-effect-legendary",
                    Developer = "BioWare",
                    Description = "La trilogía original de Mass Effect remasterizada.",
                    ReleaseDate = new DateTimeOffset(2021, 5, 14, 0, 0, 0, TimeSpan.Zero),
                    Status = GameStatus.Pending,
                    Ownership = GameOwnership.Owned,
                    UserId = DemoUserId
                });
        }

        if (!await dbContext.Books.AnyAsync(book => book.UserId == DemoUserId && book.ExternalId != null && book.ExternalId.StartsWith("azoka-2026-"), cancellationToken))
        {
            dbContext.Books.AddRange(
                new Book
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333001"),
                    Title = "Jakin 271 Euskal kultura 2025",
                    Author = "Zenbait egile",
                    ExternalId = "azoka-2026-9135",
                    Publisher = "Jakin",
                    Language = "Euskara",
                    PublicationDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    CoverUrl = "https://intraneta.durangokoazoka.eus/uploads/denda/t/t_Azala-271-6ac902676390f6.05203980.webp",
                    Description = "Novedad cultural presentada en la 61.ª Durangoko Azoka.",
                    Status = MediaStatus.Planned,
                    Ownership = MediaOwnership.Wishlist,
                    UserId = DemoUserId
                },
                new Book
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333002"),
                    Title = "Katta. Museoa",
                    Author = "Miren Agur Meabe Plaza",
                    ExternalId = "azoka-2026-9524",
                    Isbn = "9788413606651",
                    Publisher = "Elkar",
                    Language = "Euskara",
                    PublicationDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    CoverUrl = "https://intraneta.durangokoazoka.eus/uploads/denda/t/t_9788413606651-6afb76d05348e5.74188753.webp",
                    Description = "Katta eta Sare zientzien museora doaz. Literatura infantil y juvenil de 3 a 6 años.",
                    Status = MediaStatus.Planned,
                    Ownership = MediaOwnership.Wishlist,
                    UserId = DemoUserId
                },
                new Book
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333003"),
                    Title = "Mekajokoak",
                    Author = "Régine Elosegi Blanc",
                    ExternalId = "azoka-2026-9214",
                    Language = "Euskara",
                    PublicationDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    CoverUrl = "https://intraneta.durangokoazoka.eus/uploads/denda/t/t_Mekajokoak-6ace227c148c44.11608146.webp",
                    Description = "Novedad presentada en la 61.ª Durangoko Azoka.",
                    Status = MediaStatus.Planned,
                    Ownership = MediaOwnership.Wishlist,
                    UserId = DemoUserId
                },
                new Book
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333004"),
                    Title = "Euskara eta Digitalitatea",
                    Author = "Zenbait egile",
                    ExternalId = "azoka-2026-8868",
                    Language = "Euskara",
                    PublicationDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    CoverUrl = "https://intraneta.durangokoazoka.eus/uploads/denda/t/t_Euskaraetadigitalitatea-6abfa89585eb42.12080049.webp",
                    Description = "Hamar begirada eginikoari eta egitekoari.",
                    Status = MediaStatus.Planned,
                    Ownership = MediaOwnership.Wishlist,
                    UserId = DemoUserId
                },
                new Book
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333005"),
                    Title = "Erroman Dornaku Olaetxea: Bizitza eta lana",
                    Author = "Mikel Lakasta",
                    ExternalId = "azoka-2026-9350",
                    Language = "Euskara",
                    PublicationDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    CoverUrl = "https://intraneta.durangokoazoka.eus/uploads/denda/t/t_FRONT-DORNAKU-6aec34bc2dab91.30346679.webp",
                    Status = MediaStatus.Planned,
                    Ownership = MediaOwnership.Wishlist,
                    UserId = DemoUserId
                },
                new Book
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333006"),
                    Title = "Breve luz",
                    Author = "Luis Gutiérrez Larrea",
                    ExternalId = "azoka-2026-8606",
                    Language = "Español",
                    PublicationDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    CoverUrl = "https://intraneta.durangokoazoka.eus/uploads/denda/t/t_Breve-luzx300-6ab3c6a7089f21.52405426.webp",
                    Status = MediaStatus.Planned,
                    Ownership = MediaOwnership.Wishlist,
                    UserId = DemoUserId
                },
                new Book
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333007"),
                    Title = "Haize baserrian",
                    Author = "Mash Shu",
                    ExternalId = "azoka-2026-8817",
                    Isbn = "9788413707365",
                    Language = "Euskara",
                    PublicationDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    CoverUrl = "https://intraneta.durangokoazoka.eus/uploads/denda/t/t_9788413707365-6abe6445b06253.45725596.webp",
                    Status = MediaStatus.Planned,
                    Ownership = MediaOwnership.Wishlist,
                    UserId = DemoUserId
                },
                new Book
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333008"),
                    Title = "ENE KANTAK AMAGOIA DRAGOIAREN EZKATAK",
                    Author = "Nerea Urbizu Ruiz",
                    ExternalId = "azoka-2026-8843",
                    Language = "Euskara",
                    PublicationDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    CoverUrl = "https://intraneta.durangokoazoka.eus/uploads/denda/t/t_Azala-1088x1280-6abf6d91241ae8.73346571.webp",
                    Status = MediaStatus.Planned,
                    Ownership = MediaOwnership.Wishlist,
                    UserId = DemoUserId
                },
                new Book
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333009"),
                    Title = "Espazioko adiskide Urko",
                    Author = "Sally Rippin",
                    ExternalId = "azoka-2026-8861",
                    Isbn = "9788427151567",
                    Language = "Euskara",
                    PublicationDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    CoverUrl = "https://intraneta.durangokoazoka.eus/uploads/denda/t/t_9788427151567-2-6abfa167eeaaa6.95306911.webp",
                    Status = MediaStatus.Planned,
                    Ownership = MediaOwnership.Wishlist,
                    UserId = DemoUserId
                },
                new Book
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333010"),
                    Title = "La educación humanizada",
                    Author = "Begoña Garamendi Ibarra",
                    ExternalId = "azoka-2026-9708",
                    Language = "Español",
                    PublicationDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    CoverUrl = "https://intraneta.durangokoazoka.eus/uploads/denda/t/t_20261202133443-00001-6b1006c1338063.62601998.webp",
                    Description = "Claves para el bienestar socioemocional del profesorado y del alumnado.",
                    Status = MediaStatus.Planned,
                    Ownership = MediaOwnership.Wishlist,
                    UserId = DemoUserId
                },
                new Book
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333011"),
                    Title = "Laminak",
                    Author = "Yolanda Larreategui",
                    ExternalId = "azoka-2026-8853",
                    Isbn = "9788413708362",
                    Language = "Euskara",
                    PublicationDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
                    CoverUrl = "https://intraneta.durangokoazoka.eus/uploads/denda/t/t_9788413708362-6ac76567b077c7.28516205.webp",
                    Status = MediaStatus.Planned,
                    Ownership = MediaOwnership.Wishlist,
                    UserId = DemoUserId
                });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
