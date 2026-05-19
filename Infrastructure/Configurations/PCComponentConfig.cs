using APBD_task7.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace APBD_task7.Infrastructure.Configurations
{
    public class PCComponentConfig : IEntityTypeConfiguration<PCComponent>
    {
        public void Configure(EntityTypeBuilder<PCComponent> builder)
        {
            builder.HasKey(e => new { e.PCId, e.ComponentCode });

            builder.HasOne(e => e.PC)
                    .WithMany(e => e.PCComponents)
                    .HasForeignKey(e => e.PCId)
                    .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.Component)
                   .WithMany(e => e.PCComponents)
                   .HasForeignKey(e => e.ComponentCode)
                   .OnDelete(DeleteBehavior.Cascade);


            builder.HasData(
                new PCComponent
                {
                    PCId = 1,
                    ComponentCode = "I5-14600K",
                    Amount = 1
                },
                new PCComponent
                {
                    PCId = 2,
                    ComponentCode = "R5-7600X",
                    Amount = 1
                },
                new PCComponent
                {
                    PCId = 2,
                    ComponentCode = "VENG-D5",
                    Amount = 1
                }
            );
        }
    }
}
