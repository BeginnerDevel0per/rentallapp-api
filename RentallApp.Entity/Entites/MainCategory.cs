using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Entity.Entites
{
    public class MainCategory : BaseEntity
    {

        public string Name { get; set; }

        public ICollection<SubCategory> SubCategories { get; set; }
    }
}
