using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RentallApp.Entity.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Repository.Seeds
{

    public class MainCategorySeed : IEntityTypeConfiguration<MainCategory>
    {
        public void Configure(EntityTypeBuilder<MainCategory> builder)
        {
            // Sabit tarih vererek her migration'da değişmesini önlüyoruz.
            var createDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                // Görseldeki Kategoriler
                new MainCategory { Id = Guid.Parse("10000000-0000-0000-0000-000000000001"), Name = "Araçlar", Slug = "araclar", CreateDate = createDate },
                new MainCategory { Id = Guid.Parse("20000000-0000-0000-0000-000000000002"), Name = "Bilgisayar", Slug = "bilgisayar", CreateDate = createDate },
                new MainCategory { Id = Guid.Parse("30000000-0000-0000-0000-000000000003"), Name = "Ev Eşyası", Slug = "ev-esyasi", CreateDate = createDate },
                new MainCategory { Id = Guid.Parse("40000000-0000-0000-0000-000000000004"), Name = "Spor", Slug = "spor", CreateDate = createDate },
                new MainCategory { Id = Guid.Parse("50000000-0000-0000-0000-000000000005"), Name = "Kamera", Slug = "kamera", CreateDate = createDate },
                new MainCategory { Id = Guid.Parse("60000000-0000-0000-0000-000000000006"), Name = "Aletler", Slug = "aletler", CreateDate = createDate },
                new MainCategory { Id = Guid.Parse("70000000-0000-0000-0000-000000000007"), Name = "Nakliye", Slug = "nakliye", CreateDate = createDate },
                new MainCategory { Id = Guid.Parse("80000000-0000-0000-0000-000000000008"), Name = "Mobilya", Slug = "mobilya", CreateDate = createDate },
                new MainCategory { Id = Guid.Parse("90000000-0000-0000-0000-000000000009"), Name = "Alışveriş", Slug = "alisveris", CreateDate = createDate },

                // Özel İstek
                new MainCategory { Id = Guid.Parse("a0000000-0000-0000-0000-00000000000a"), Name = "Mangal", Slug = "mangal", CreateDate = createDate },

                // Diğer Gerekli Genel Kategoriler
                new MainCategory { Id = Guid.Parse("b0000000-0000-0000-0000-00000000000b"), Name = "Genel Elektronik", Slug = "genel-elektronik", CreateDate = createDate },
                new MainCategory { Id = Guid.Parse("c0000000-0000-0000-0000-00000000000c"), Name = "Giyim & Moda", Slug = "giyim-moda", CreateDate = createDate },
                new MainCategory { Id = Guid.Parse("d0000000-0000-0000-0000-00000000000d"), Name = "Hobi & Eğlence", Slug = "hobi-eglence", CreateDate = createDate }
            );
        }
    }
}