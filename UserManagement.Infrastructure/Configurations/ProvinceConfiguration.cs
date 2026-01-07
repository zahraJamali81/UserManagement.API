using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using UserManagement.Domain.Entities;

namespace UserManagement.Infrastructure.Configurations
{
    public class ProvinceConfiguration : IEntityTypeConfiguration<Province>
    {
        public void Configure(EntityTypeBuilder<Province> builder)
        {
            builder.ToTable("Provinces");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Slug)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(p => p.Slug).IsUnique();

            builder.HasData(
                new Province { Id = 1, Name = "tehran", Slug = "08" },
                new Province { Id = 2, Name = "isfahan", Slug = "10" },
                new Province { Id = 3, Name = "khorasan-razavi", Slug = "30" },
                new Province { Id = 4, Name = "fars", Slug = "14" },
                new Province { Id = 5, Name = "khuzestan", Slug = "13" },
                new Province { Id = 6, Name = "gilan", Slug = "19" },
                new Province { Id = 7, Name = "mazandaran", Slug = "27" },
                new Province { Id = 8, Name = "azarbaijan-sharghi", Slug = "01" },
                new Province { Id = 9, Name = "kerman", Slug = "29" },
                new Province { Id = 10, Name = "qom", Slug = "25" }
            );
        }
    }
}
