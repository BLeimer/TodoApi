using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Todo.Core;
using Todo.Core.Entities;
using Todo.Data;

namespace Todo.Server
{
    public static class Extensions
    {
        public static IServiceCollection SetupServerServices(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            return services;
        }
    }
}
