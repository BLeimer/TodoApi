using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todo.Core.Entities.Categories;
using Todo.Core.Entities.TodoItems;

namespace Todo.Core.Entities.Categoies
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepository<Category> repository;

        public CategoryService(IRepository<Category> repository)
        {
            this.repository = repository;
        }

        public async Task AddAsync(Category item)
        {
            await repository.AddAsync(item);
        }

        public async Task DeleteAsync(int id)
        {
            await repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await repository.GetAllAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await repository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(Category item)
        {
            await repository.UpdateAsync(item);

        }
    }


}
