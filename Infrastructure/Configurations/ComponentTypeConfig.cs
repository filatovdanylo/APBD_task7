using APBD_task7.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD_task7.Infrastructure.Configurations
{
    public class ComponentTypeConfig : IEntityTypeConfiguration<ComponentType>
    {
        public void Configure(EntityTypeBuilder<ComponentType> builder)
        {
            builder.Property(e => e.Abbreviation).HasMaxLength(30);
            builder.Property(e => e.Name).HasMaxLength(150);

            builder.HasMany(e => e.Components)
                   .WithOne(c => c.ComponentType)
                   .HasForeignKey(c => c.ComponentTypeId);

            builder.HasData(
                new ComponentType
                {
                    Id = 1,
                    Abbreviation = "CPU",
                    Name = "Central Processing Unit"
                },
                new ComponentType
                {
                    Id = 2,
                    Abbreviation = "HDD",
                    Name = "Hard Disk Drive"
                },
                new ComponentType
                {
                    Id = 3,
                    Abbreviation = "RAM",
                    Name = "Random Access Memory"
                }
            );
        }
    }
}
