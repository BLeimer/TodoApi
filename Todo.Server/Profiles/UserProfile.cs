using AutoMapper;
using Todo.Core.Entities.TodoItems;
using Todo.Core.Entities.Users;

namespace Todo.Server.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<UserDtoResponse, User>().ReverseMap();
            CreateMap<UserDtoRequest, User>().ReverseMap();
        }
    }
}
