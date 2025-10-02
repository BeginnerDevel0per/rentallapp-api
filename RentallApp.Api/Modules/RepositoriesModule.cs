using Autofac;
using RentallApp.Core.Repositories;
using RentallApp.Core.UnitOfWork;
using RentallApp.Repository.Context;
using RentallApp.Repository.Repositories;
using RentallApp.Repository.UnitOfWork;
using System.ComponentModel;
using System.Reflection;
using Module = Autofac.Module;
namespace RentallApp.Api.Modules
{
    public class RepositoriesModule : Module
    {

        protected override void Load(ContainerBuilder builder)
        {
            var apiAssembly = Assembly.GetExecutingAssembly();

            builder.RegisterGeneric(typeof(GenericRepository<>)).As(typeof(IGenericRepository<>)).InstancePerLifetimeScope();


            builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerLifetimeScope();

            var repositoryAssembly = Assembly.GetAssembly(typeof(AppDbContext));


            builder.RegisterAssemblyTypes(apiAssembly, repositoryAssembly).Where(x => x.Name.EndsWith("Repository")).AsImplementedInterfaces().InstancePerLifetimeScope();
        }
    }
}
