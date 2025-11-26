using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todo.Core.Entities.TodoItems;

namespace Todo.Core.Entities.Categories
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task AddAsync(Category item);
        Task UpdateAsync(Category item);
        Task DeleteAsync(int id);
    }
}
