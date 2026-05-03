using AnimeService.Core.Entities;
using AnimeService.Core.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AnimeService.Infrastructure.Data;

public class AnimeDbContext : IdentityDbContext<AppUser>
{
    public AnimeDbContext(DbContextOptions<AnimeDbContext> options) : base(options) { }

    public DbSet<AnimeTitle> AnimeTitles => Set<AnimeTitle>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Season> Seasons => Set<Season>();
    public DbSet<Episode> Episodes => Set<Episode>();
    public DbSet<WatchHistory> WatchHistories => Set<WatchHistory>();
    public DbSet<Like> Likes => Set<Like>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AnimeTitle>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(256);
            entity.Property(e => e.TitleOriginal).HasMaxLength(256);
            entity.Property(e => e.Description).HasMaxLength(4000);
            entity.Property(e => e.PosterPath).HasMaxLength(512);
            entity.Property(e => e.Type).HasConversion<string>().HasMaxLength(16);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");

            entity.HasMany(e => e.Genres)
                .WithMany(g => g.AnimeTitles)
                .UsingEntity<AnimeGenre>(
                    j => j.HasOne(ag => ag.Genre).WithMany().HasForeignKey(ag => ag.GenreId),
                    j => j.HasOne(ag => ag.AnimeTitle).WithMany().HasForeignKey(ag => ag.AnimeTitleId),
                    j =>
                    {
                        j.HasKey(ag => new { ag.AnimeTitleId, ag.GenreId });
                        j.ToTable("AnimeGenre");
                    });

            entity.HasMany(e => e.Seasons)
                .WithOne(s => s.AnimeTitle)
                .HasForeignKey(s => s.AnimeTitleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Episodes)
                .WithOne(ep => ep.AnimeTitle)
                .HasForeignKey(ep => ep.AnimeTitleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Likes)
                .WithOne(l => l.AnimeTitle)
                .HasForeignKey(l => l.AnimeTitleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.Comments)
                .WithOne(c => c.AnimeTitle)
                .HasForeignKey(c => c.AnimeTitleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Genre>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(64);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        builder.Entity<Season>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasMany(e => e.Episodes)
                .WithOne(ep => ep.Season)
                .HasForeignKey(ep => ep.SeasonId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Episode>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(256);
            entity.Property(e => e.VideoPath).IsRequired().HasMaxLength(512);
            entity.Property(e => e.UploadedAt).HasDefaultValueSql("NOW()");

            entity.HasMany(e => e.WatchHistories)
                .WithOne(wh => wh.Episode)
                .HasForeignKey(wh => wh.EpisodeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<WatchHistory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.WatchedAt).HasDefaultValueSql("NOW()");
            entity.HasIndex(e => new { e.UserId, e.EpisodeId });
        });

        builder.Entity<Like>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => new { e.UserId, e.AnimeTitleId }).IsUnique();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
        });

        builder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Text).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
        });

        builder.Entity<AppUser>(entity =>
        {
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(128);
            entity.Property(e => e.AvatarPath).HasMaxLength(512);
            entity.Property(e => e.RegisteredAt).HasDefaultValueSql("NOW()");
        });

        // Rename Identity tables to lowercase for PostgreSQL
        builder.Entity<IdentityRole>(entity => entity.ToTable("AspNetRoles"));
        builder.Entity<IdentityRoleClaim<string>>(entity => entity.ToTable("AspNetRoleClaims"));
        builder.Entity<IdentityUserRole<string>>(entity => entity.ToTable("AspNetUserRoles"));
        builder.Entity<IdentityUserClaim<string>>(entity => entity.ToTable("AspNetUserClaims"));
        builder.Entity<IdentityUserLogin<string>>(entity => entity.ToTable("AspNetUserLogins"));
        builder.Entity<IdentityUserToken<string>>(entity => entity.ToTable("AspNetUserTokens"));
    }
}
