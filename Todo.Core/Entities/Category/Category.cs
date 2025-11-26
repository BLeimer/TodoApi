using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todo.Core.Entities.TodoItems;

namespace Todo.Core.Entities.Categories
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<TodoItem> TodoItems { get; set; }

    }
}
