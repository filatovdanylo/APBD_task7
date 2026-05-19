using APBD_task7.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD_task7.Infrastructure.Configurations
{
    public class ComponentManufacturerConfig : IEntityTypeConfiguration<ComponentManufacturer>
    {
        public void Configure(EntityTypeBuilder<ComponentManufacturer> builder)
        {
            builder.Property(e => e.Abbreviation).HasMaxLength(30);
            builder.Property(e => e.FullName).HasMaxLength(300);

            builder.HasMany(e => e.Components)
                .WithOne(c => c.ComponentManufacturer)
                .HasForeignKey(c => c.ComponentManufacturerId);

            builder.HasData(
                 new ComponentManufacturer
                 {
                     Id = 1,
                     Abbreviation = "Intel",
                     FullName = "Intel Corporation",
                     FoundationDate = new DateOnly(1968, 7, 18)
                 },
                 new ComponentManufacturer
                 {
                     Id = 2,
                     Abbreviation = "AMD",
                     FullName = "Advanced Micro Devices",
                     FoundationDate = new DateOnly(1969, 5, 1)
                 },
                 new ComponentManufacturer
                 {
                     Id = 3,
                     Abbreviation = "ASUS",
                     FullName = "ASUSTeK Computer Inc.",
                     FoundationDate = new DateOnly(1989, 4, 2)
                 },
                 new ComponentManufacturer
                 {
                     Id = 4,
                     Abbreviation = "Corsair",
                     FullName = "Corsair Gaming, Inc.",
                     FoundationDate = new DateOnly(1994, 1, 1)
                 }
             );
        }
    }
}
