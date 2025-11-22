using AutoMapper;
using Todo.Core.Entities.TodoItems;

namespace Todo.Server.Profiles
{
    public class TodoItemProfile : Profile
    {
        public TodoItemProfile()
        {
            CreateMap<TodoItemDto, TodoItem>().ReverseMap();
        }
    }
}
