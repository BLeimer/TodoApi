using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo.Core.Entities.TodoItems
{
    public class TodoItemService : ITodoItemService
    {
        private readonly IRepository<TodoItem> repository;

        public TodoItemService(IRepository<TodoItem> repository)
        {
            this.repository = repository;
        }

        public async Task AddAsync(TodoItem item)
        {
            await repository.AddAsync(item);
        }

        public async Task DeleteAsync(int id)
        {
            await repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<TodoItem>> GetAllAsync()
        {
            return await repository.GetAllAsync();
        }

        public async Task<TodoItem?> GetByIdAsync(int id)
        {
            return await repository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(TodoItem item)
        {
            await repository.UpdateAsync(item);

        }
    }
}
