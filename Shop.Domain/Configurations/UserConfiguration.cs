using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shop.Domain.Entities;

namespace Shop.Domain.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.HasIndex(u => u.Email)
            .IsUnique();


        builder.Property(u => u.Role)
            .IsRequired();

        builder.ToTable(t => t.HasCheckConstraint("CK_User_Role", "[Role] >= 0 AND [Role] <= 3"));


        builder.Property(u => u.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.ToTable(t => t.HasCheckConstraint("CK_User_FirstName_Min", "LEN(LTRIM(RTRIM([FirstName]))) >= 1"));
        builder.ToTable(t => t.HasCheckConstraint("CK_User_LastName_Min", "LEN(LTRIM(RTRIM([LastName]))) >= 1"));

       
        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(u => u.Username)
            .IsUnique();

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(255);


        builder.Property(u => u.CreatedAt)
            .HasDefaultValueSql("GETDATE()")
            .ValueGeneratedOnAdd();
    }
}