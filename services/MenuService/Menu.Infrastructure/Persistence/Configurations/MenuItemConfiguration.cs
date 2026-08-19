using MenuSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MenuSystem.Infrastructure.Persistence.Configurations;

public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.HasKey(mi => mi.Id);

        builder.Property(mi => mi.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(mi => mi.Description)
            .HasMaxLength(500);

        builder.OwnsOne(mi => mi.Price, pb =>
        {
            pb.Property(p => p.Amount)
                .HasColumnName("Price")
                .HasPrecision(18, 2)
                .IsRequired();
        });

        builder.Property(mi => mi.DurationMinutes)
            .IsRequired();

        builder.Property(mi => mi.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(mi => mi.ImageUrl)
            .HasMaxLength(500);

        builder.Property(mi => mi.CategoryId)
            .IsRequired();

        builder.Ignore(mi => mi.DomainEvents);
    }
}
