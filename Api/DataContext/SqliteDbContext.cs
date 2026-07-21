using GameWish.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameWish.Api.Storage;

public class SqliteDbContext : DbContext
{
    public SqliteDbContext(DbContextOptions<SqliteDbContext> options)
        : base(options)
    {
    }

    public DbSet<Game> Games => Set<Game>();

    public DbSet<GameImage> GameImages => Set<GameImage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Game>(entity =>
        {
            entity.ToTable("games", table =>
            {
                table.HasCheckConstraint(
                    "CK_games_title_not_empty",
                    "length(trim(title)) > 0");
                table.HasCheckConstraint(
                    "CK_games_price_non_negative",
                    "price >= 0");
            });
            entity.HasKey(game => game.Id);
            entity.Ignore(game => game.HasImage);
            entity.Property(game => game.Id).HasColumnName("id").HasConversion(id => id.ToString("D").ToLowerInvariant(), value => Guid.Parse(value)).HasMaxLength(36);
            entity.Property(game => game.Title).HasColumnName("title").IsRequired();
            entity.Property(game => game.Description).HasColumnName("description");
            entity.Property(game => game.Genre).HasColumnName("genre").HasConversion<string>().IsRequired();
            entity.Property(game => game.Platform).HasColumnName("platform").HasConversion<string>().IsRequired();
            entity.Property(game => game.Studio).HasColumnName("studio");
            entity.Property(game => game.Publisher).HasColumnName("publisher");
            entity.Property(game => game.ReleaseDate).HasColumnName("release_date").HasConversion(date => date.ToString("yyyy-MM-dd"), value => DateOnly.Parse(value)).IsRequired();
            entity.Property(game => game.Price).HasColumnName("price").HasColumnType("DECIMAL(10,2)").IsRequired();
        });

        modelBuilder.Entity<GameImage>(entity =>
        {
            entity.ToTable("game_images");
            entity.HasKey(image => image.GameId);
            entity.Property(image => image.GameId).HasColumnName("game_id").HasConversion(id => id.ToString("D").ToLowerInvariant(), value => Guid.Parse(value)).HasMaxLength(36);
            entity.Property(image => image.Data).HasColumnName("data").IsRequired();
            entity.Property(image => image.ContentType).HasColumnName("content_type").HasMaxLength(100).IsRequired();
            entity.Property(image => image.FileName).HasColumnName("file_name").HasMaxLength(255).IsRequired();
            entity.HasOne<Game>().WithOne().HasForeignKey<GameImage>(image => image.GameId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}