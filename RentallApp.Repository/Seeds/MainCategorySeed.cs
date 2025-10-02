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
            //builder.HasData(new MainCategory
            //{
            //    Id = Guid.Parse("e7e617fa-88a6-4927-8587-da39a0880629"),
            //    Name = "Telefon&Aksesuar",
            //    CreateDate = DateTime.Now
            //});
        }
    }
}
