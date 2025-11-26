using AutoMapper;
using Todo.Core.Entities.Categories;
using Todo.Core.Entities.TodoItems;

namespace Todo.Server.Profiles
{
    public class CategoryProfile : Profile
    {
        public CategoryProfile()
        {
            CreateMap<CategoryDtoResponse, Category>().ReverseMap();
            CreateMap<CategoryDtoRequest, Category>().ReverseMap();
        }
    }
}
