using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Movie.Data.Entities;
namespace Movie.Data.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.UserName).IsRequired().HasMaxLength(100);
        builder.Property(r => r.Comment).IsRequired().HasMaxLength(1000);
        builder.ToTable("Reviews");
    }
}
