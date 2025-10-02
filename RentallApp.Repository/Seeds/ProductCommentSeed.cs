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
    internal class ProductCommentSeed : IEntityTypeConfiguration<ProductComment>
    {
        public void Configure(EntityTypeBuilder<ProductComment> builder)
        {
            builder.HasOne(pc => pc.ReviewingUser)
     .WithMany()
     .HasForeignKey(pc => pc.ReviewingUserId)
     .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(pc => pc.Product)
    .WithMany(p => p.ProductComments)
    .HasForeignKey(pc => pc.ProductId)
    .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
