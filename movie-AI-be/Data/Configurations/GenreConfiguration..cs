
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using movie_AI_BE.Entities;

namespace movie_AI_BE.Persistence.Configurations;

public sealed class GenreConfiguration : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        builder.ToTable("genres");

        builder.HasKey(g => g.Id);

        builder.Property(g => g.Id).ValueGeneratedOnAdd();

        builder.Property(g => g.GenreUuid).HasDefaultValueSql("gen_random_uuid()").IsRequired();

        builder.HasIndex(g => g.GenreUuid).IsUnique();

        builder.Property(g => g.GenreName).HasMaxLength(100).IsRequired();

        builder.HasIndex(g => g.GenreName).IsUnique();

        builder.Property(g => g.CreatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        builder.Property(g => g.UpdatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
    }
}
