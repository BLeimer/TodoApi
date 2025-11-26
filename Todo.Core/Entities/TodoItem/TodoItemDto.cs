using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todo.Core.Enum;

namespace Todo.Core.Entities.TodoItems
{
    public class TodoItemDtoResponse
    {
        public string Description { get; set; } = string.Empty;
        public int CategoryId { get; set; }
    }

    public class TodoItemDtoRequest
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public Status Status { get; set; }
        public int UserId { get; set; }
        public int CategoryId { get; set; }
    }
}
