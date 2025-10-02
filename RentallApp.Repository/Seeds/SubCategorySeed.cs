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
    public class SubCategorySeed : IEntityTypeConfiguration<SubCategory>
    {
        public void Configure(EntityTypeBuilder<SubCategory> builder)
        {
            //builder.HasData(new SubCategory
            //{
            //    Id = Guid.NewGuid(),
            //    Name = "Kılıf",
            //    CreateDate = DateTime.Now,
            //    MainCategoryId = Guid.Parse("e7e617fa-88a6-4927-8587-da39a0880629") // ilişkiyi sağlar
            //});
        }
    }
}
