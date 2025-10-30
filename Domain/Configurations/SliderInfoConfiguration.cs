using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Domain.Configurations
{
    public class SliderInfoConfiguration : IEntityTypeConfiguration<SliderInfo>
    {
        public void Configure(EntityTypeBuilder<SliderInfo> builder)
        {
            builder.Property(s => s.Title)
                    .IsRequired()
                    .HasMaxLength(100);
            builder.Property(s => s.Description)
                    .IsRequired()
                    .HasMaxLength(100);
            builder.Property(s => s.SignInImage)
                    .IsRequired()
                    .HasMaxLength(100);
        }
    }
}
