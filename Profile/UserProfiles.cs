using AutoMapper;
using UserAuth.DTOs;
using UserAuth.models;

namespace UserAuth.Profiles
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<User,ResponseUser>().ReverseMap(); //get
            CreateMap<RequestUser,User>(); //Post

        }
    }
}