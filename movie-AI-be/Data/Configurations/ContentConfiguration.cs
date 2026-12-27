
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using movie_AI_BE.Entities;

namespace movie_AI_BE.Persistence.Configurations;

public sealed class ContentConfiguration : IEntityTypeConfiguration<Content>
{
    public void Configure(EntityTypeBuilder<Content> builder)
    {
        builder.ToTable("contents");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.ContentUuid).HasDefaultValueSql("gen_random_uuid()").IsRequired();

        builder.HasIndex(c => c.ContentUuid).IsUnique();

        builder.Property(c => c.Title).HasMaxLength(200).IsRequired();

        builder.Property(c => c.Year).IsRequired();

        builder.Property(c => c.Type).IsRequired();

        builder.Property(c => c.Description).HasMaxLength(3000).IsRequired();

        builder.Property(c => c.Poster).HasMaxLength(2048).IsRequired();

        builder.Property(c => c.YoutubeLink).HasMaxLength(2048);

        builder.Property(c => c.Status).IsRequired();

        builder.Property(c => c.IsMembersOnly).HasDefaultValue(false).IsRequired();

        builder.Property(c => c.CreatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        builder.Property(c => c.UpdatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
    }
}
