using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todo.Core.Entities.TodoItems;

namespace Todo.Core.Entities.Users
{
    public class User
    {
        public int Id {  get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public ICollection<TodoItem> TodoItem { get; set; }

    }
}
