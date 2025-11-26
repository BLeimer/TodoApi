using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo.Core.Entities.TodoItems
{
    public class TodoItemHistory
    {
        public int Id { get; set; }
        public int TodoItemId { get; set; }
        public string Action { get; set; } = string.Empty;  // Created, Updated, Deleted, Restored
        public DateTime Timestamp { get; set; }
        public int UserId { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
    }
}
