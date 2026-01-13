
using Bilet16.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Bilet16.Configurations
{
    public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x=>x.Name).IsRequired().HasMaxLength(128);
            builder.Property(x=>x.ImagePath).IsRequired();
            builder.HasOne(x=>x.Position).WithMany(x=>x.Trainers).HasForeignKey(x=>x.PositionId).HasPrincipalKey( x=>x.Id).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
