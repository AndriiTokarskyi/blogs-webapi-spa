using Autofac;
using BlogsApp.Core.Models;

namespace BlogsApp.Core
{

    public class ModuloCore : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<BlogsDbContext>().AsSelf();
        }
    }
}
