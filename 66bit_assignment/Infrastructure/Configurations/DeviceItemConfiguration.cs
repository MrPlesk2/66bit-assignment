using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Features.DeviceItems;

namespace Infrastructure.Configurations
{
    public class DeviceItemConfiguration : IEntityTypeConfiguration<DeviceItem>
    {
        public void Configure(EntityTypeBuilder<DeviceItem> builder)
        {
            builder.ToTable("device_items");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Model)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(x => x.Price)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(x => x.ImageUrl)
                .HasMaxLength(500);

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt);

            builder.HasOne(x => x.Manufacturer)
                .WithMany(x => x.DeviceItems)
                .HasForeignKey(x => x.ManufacturerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.DeviceType)
                .WithMany(x => x.DeviceItems)
                .HasForeignKey(x => x.DeviceTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Country)
                .WithMany(x => x.DeviceItems)
                .HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.ManufacturerId);
            builder.HasIndex(x => x.DeviceTypeId);
            builder.HasIndex(x => x.CountryId);
            builder.HasIndex(x => x.Price);
            builder.HasIndex(x => x.Model);
        }
    }
}