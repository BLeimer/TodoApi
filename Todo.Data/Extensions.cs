using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todo.Core;
using Todo.Core.Entities.Categoies;
using Todo.Core.Entities.Categories;
using Todo.Core.Entities.TodoItems;
using Todo.Core.Entities.Users;

namespace Todo.Data
{
    public static class Extensions
    {
         public static IServiceCollection SetupServices(this IServiceCollection services)
        {
            services.AddScoped<ITodoItemService, TodoItemService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));


            return services;
        }
    }
}
