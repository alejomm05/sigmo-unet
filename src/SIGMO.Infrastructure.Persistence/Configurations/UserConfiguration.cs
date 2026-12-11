using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(user => user.Id);

        builder.Property(user => user.FirstName).HasMaxLength(User.MaxNameLength).IsRequired();
        builder.Property(user => user.LastName).HasMaxLength(User.MaxNameLength).IsRequired();
        builder.Property(user => user.Username).HasMaxLength(User.MaxUsernameLength).IsRequired();
        builder.Property(user => user.Email).HasMaxLength(User.MaxEmailLength).IsRequired();
        builder.Property(user => user.PasswordHash).HasMaxLength(500).IsRequired();
        builder.Property(user => user.Role).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(user => user.IsActive).IsRequired();

        builder.Property(user => user.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(user => user.DeletedAt).HasColumnType("timestamp with time zone");

        builder.Ignore(user => user.FullName);

        builder.HasIndex(user => user.Username)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        builder.HasIndex(user => user.Email)
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");
    }
}
