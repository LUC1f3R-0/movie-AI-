using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using movie_AI_BE.Entities;

namespace movie_AI_BE.Persistance.Configurations;

public class SessionConfigurations : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        // Table
        builder.ToTable("sessions");
        
        // Primary Key
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedOnAdd();
        // Session UUID
        builder.Property(s => s.SessionUuid).HasDefaultValueSql("gen_random_uuid()").ValueGeneratedOnAdd().IsRequired();
        builder.HasIndex(s => s.SessionUuid).IsUnique();
        
        // Refresh Token
        builder.Property(s => s.RefreshTokenHash).HasMaxLength(64).IsRequired();
        builder.HasIndex(s => s.RefreshTokenHash).IsUnique();

        // Device Information
        builder.Property(s => s.IpAddress).HasMaxLength(45);
        builder.Property(s => s.DeviceId).HasMaxLength(128);
        builder.Property(s => s.DeviceName).HasMaxLength(255);
        // Timestamps
        builder.Property(s => s.Expired_atutc).IsRequired();
        builder.Property(s => s.Created_atutc).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        builder.Property(s => s.Updated_atutc).HasDefaultValueSql("CURRENT_TIMESTAMP").IsRequired();
        builder.Property(s => s.Revoked_atutc).IsRequired(false);
        // Indexes
        builder.HasIndex(s => s.UserId);
        builder.HasIndex(s => s.Expired_atutc);
        // Foreign Key Relationship
        builder.HasOne(s => s.User).WithMany(u => u.Sessions).HasForeignKey(s => s.UserId).IsRequired().OnDelete(DeleteBehavior.Cascade);
    }
}