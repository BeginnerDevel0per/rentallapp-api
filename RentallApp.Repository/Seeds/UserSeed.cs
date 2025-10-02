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
    public class UserSeed : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
           // builder.HasData(new User { Id = Guid.NewGuid(), Name = "muhammet ali", Surname = "Çomak", PhoneNumber = "05065121089", Email = "muhammetali4321@hotmail.com", Password = "zm5dRK5jbYJ8H+sAHWDbLP95i8NeG+3qK78r//q9hWs=", CreateDate = DateTime.Now, EmailValidation=true });
        }
    }
}
