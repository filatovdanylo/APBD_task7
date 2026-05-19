using APBD_task7.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD_task7.Infrastructure.Configurations
{
    public class PCConfig : IEntityTypeConfiguration<PC>
    {
        public void Configure(EntityTypeBuilder<PC> builder)
        {
            builder.Property(e => e.Name).HasMaxLength(50);
            builder.Property(e => e.Weight).HasColumnType("float(5)");

            builder.HasData(
                new PC
                {
                    Id = 1,
                    Name = "Vanguard Elite Gaming",
                    Weight = 16.8,
                    Warranty = 36,
                    CreatedAt = new DateTime(2024, 06, 15),
                    Stock = 7
                },
                new PC
                {
                    Id = 2,
                    Name = "Nexus Studio AI",
                    Weight = 11.2,
                    Warranty = 48,
                    CreatedAt = new DateTime(2026, 01, 20),
                    Stock = 2
                },
                new PC
                {
                    Id = 3,
                    Name = "Horizon Slim Desk",
                    Weight = 6.4,
                    Warranty = 24,
                    CreatedAt = new DateTime(2026, 05, 01),
                    Stock = 25
                }
            );
        }
    }
}
