using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using UserManagement.Domain.Entities;

namespace UserManagement.Infrastructure.Configurations
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.ToTable("Cities");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Slug)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasOne(c => c.Province)
                .WithMany(p => p.Cities)
                .HasForeignKey(c => c.ProvinceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                 new City { Id = 1, Name = "تهران", Slug = "11369", ProvinceId = 1 },
                 new City { Id = 2, Name = "ری", Slug = "18157", ProvinceId = 1 },
               
                 new City { Id = 3, Name = "اصفهان", Slug = "81931", ProvinceId = 2 },
                 new City { Id = 4, Name = "کاشان", Slug = "87131", ProvinceId = 2 },
               
                 new City { Id = 5, Name = "مشهد", Slug = "91339", ProvinceId = 3 },
                 new City { Id = 6, Name = "سبزوار", Slug = "96131", ProvinceId = 3 },
               
                 new City { Id = 7, Name = "شیراز", Slug = "71339", ProvinceId = 4 },
                 new City { Id = 8, Name = "مرودشت", Slug = "73131", ProvinceId = 4 },
               
                 new City { Id = 9, Name = "اهواز", Slug = "61339", ProvinceId = 5 },
                 new City { Id = 10, Name = "خرمشهر", Slug = "64516", ProvinceId = 5 },
               
                 new City { Id = 11, Name = "رشت", Slug = "41936", ProvinceId = 6 },
                 new City { Id = 12, Name = "لاهیجان", Slug = "44136", ProvinceId = 6 },
               
                 new City { Id = 13, Name = "ساری", Slug = "48161", ProvinceId = 7 },
                 new City { Id = 14, Name = "آمل", Slug = "46131", ProvinceId = 7 },
               
                 new City { Id = 15, Name = "تبریز", Slug = "51339", ProvinceId = 8 },
                 new City { Id = 16, Name = "مراغه", Slug = "55131", ProvinceId = 8 },
               
                 new City { Id = 17, Name = "کرمان", Slug = "76139", ProvinceId = 9 },
                 new City { Id = 18, Name = "رفسنجان", Slug = "77135", ProvinceId = 9 },
               
                 new City { Id = 19, Name = "قم", Slug = "37139", ProvinceId = 10 },
                 new City { Id = 20, Name = "جعفریه", Slug = "37916", ProvinceId = 10 }
             );
        }
    }
}
