using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using movie_AI_BE.Entities;

namespace movie_AI_BE.Persistance.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).ValueGeneratedOnAdd();

        builder.Property(u => u.UserUuid).HasDefaultValueSql("gen_random_uuid()").ValueGeneratedOnAdd().IsRequired();
        builder.HasIndex(u => u.UserUuid).IsUnique();

        builder.Property(u => u.Name).HasMaxLength(100);

        builder.Property(u => u.Email).HasMaxLength(150).IsRequired();
        builder.HasIndex(u => u.Email).IsUnique();

        builder.Property(u => u.HashedPassword).HasMaxLength(500).IsRequired();

        builder.Property(u => u.TempOtpHashed).HasMaxLength(500);

        builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(30).IsRequired();
        
        builder.Property(u => u.Status).IsRequired();

        builder.Property(u => u.IsVerified).HasDefaultValue(false).IsRequired();

        builder.Property(u => u.TempOtpTimeOut);
        
        builder.Property(u => u.OtpExpiredAtUtc);
        
        builder.Property(u => u.CreatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        builder.Property(u => u.UpdatedAtUtc).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
    }
}
