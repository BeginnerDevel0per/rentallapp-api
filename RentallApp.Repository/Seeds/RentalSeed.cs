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
    internal class RentalSeed : IEntityTypeConfiguration<Rental>
    {
        public void Configure(EntityTypeBuilder<Rental> builder)
        {
            builder.HasOne(r => r.Renter)
    .WithMany()
    .HasForeignKey(r => r.RenterId)
    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
