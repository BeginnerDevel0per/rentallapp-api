using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Entity.Entites
{
    public class BaseEntity
    {
        public Guid Id { get; set; }

        public bool IsRemove { get; set; }

        public DateTime CreateDate { get; set; } = DateTime.Now;

        public DateTime? UpdateDate { get; set; }
    }
}
