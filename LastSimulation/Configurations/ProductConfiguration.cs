using LastSimulation.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LastSimulation.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Description).IsRequired().HasMaxLength(256);
            builder.Property(x => x.Image).IsRequired().HasMaxLength(1024);
            builder.Property(x => x.Price).IsRequired();
            builder.ToTable(x => {
                x.HasCheckConstraint("CK_Price","Price>0");
            });

            builder.HasOne(x => x.Category).WithMany(x => x.Products).HasForeignKey(x => x.CategoryId).HasPrincipalKey(x => x.Id);

        }
    }
}
