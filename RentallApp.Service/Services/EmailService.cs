using RentallApp.Core.Repositories;
using RentallApp.Core.Services;
using RentallApp.Core.UnitOfWork;
using RentallApp.Entity.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Service.Services
{
    public class EmailService : GenericService<EmailVerification>, IEmailService
    {
        public EmailService(IGenericRepository<EmailVerification> genericRepository, IUnitOfWork unitOfWork) : base(genericRepository, unitOfWork)
        {


        }
    }
}
