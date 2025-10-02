using Autofac;
using RentallApp.Core.Helpers;
using RentallApp.Core.Notification;
using RentallApp.Core.Securities;
using RentallApp.Core.Services;
using RentallApp.Core.StorageService;
using RentallApp.Core.UnitOfWork;
using RentallApp.Notification.Email;
using RentallApp.Repository.UnitOfWork;
using RentallApp.Service.Helpers;
using RentallApp.Service.Securities;
using RentallApp.Service.Services;
using RentallApp.StorageService;
using System.Reflection;
using Module = Autofac.Module;
namespace RentallApp.Api.Modules
{
    public class ServiceModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {

            var apiAssembly = Assembly.GetExecutingAssembly();//GET APİ LAYER.

            builder.RegisterGeneric(typeof(GenericService<>)).As(typeof(IGenericService<>)).InstancePerLifetimeScope();




            builder.RegisterType<GetToken>().As<IGetToken>().InstancePerLifetimeScope();

            builder.RegisterType<DataHash>().As<IDataHash>().InstancePerLifetimeScope();

            builder.RegisterType<EmailNotification>().As<IEmailNotification>().InstancePerLifetimeScope();

            builder.RegisterType<GetInformationFromToken>().As<IGetInformationFromToken>().InstancePerLifetimeScope();

            builder.RegisterType<ProductImageService>().As<IProductImageService>().InstancePerLifetimeScope();

            var serviceAssembly = Assembly.GetAssembly(typeof(GenericService<>));//Get Service layer.

            builder.RegisterAssemblyTypes(apiAssembly, serviceAssembly).Where(x => x.Name.EndsWith("Service")).AsImplementedInterfaces().InstancePerLifetimeScope();
        }
    }
}
