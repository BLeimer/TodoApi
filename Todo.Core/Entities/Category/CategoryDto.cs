using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Todo.Core.Entities.Categories
{
    public class CategoryDtoResponse
    {
        public string Name { get; set; } = string.Empty;
    }

    public class CategoryDtoRequest
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
