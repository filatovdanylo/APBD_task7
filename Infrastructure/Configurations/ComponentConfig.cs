using APBD_task7.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD_task7.Infrastructure.Configurations
{
    public class ComponentConfig : IEntityTypeConfiguration<Component>
    {
        public void Configure(EntityTypeBuilder<Component> builder)
        {
            builder.HasKey(e => e.Code);
            builder.Property(e => e.Code).HasColumnType("char(10)");
            builder.Property(e => e.Name).HasMaxLength(300);


            builder.HasData(
                new Component
                {
                    Code = "I5-14600K",
                    Name = "Intel Core i5 14600K",
                    Description = "Mid-range Intel CPU",
                    ComponentManufacturerId = 1,
                    ComponentTypeId = 1
                },
                new Component
                {
                    Code = "R5-7600X",
                    Name = "AMD Ryzen 5 7600X",
                    Description = "Mid-range AMD CPU",
                    ComponentManufacturerId = 2, 
                    ComponentTypeId = 1
                },
                new Component
                {
                    Code = "VENG-D5",
                    Name = "Corsair Vengeance DDR5 32GB",
                    Description = "High-performance RAM",
                    ComponentManufacturerId = 4,
                    ComponentTypeId = 3
                }
            );
        }
    }
}
