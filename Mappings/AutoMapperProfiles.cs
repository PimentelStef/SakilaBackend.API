using AutoMapper;
using SakilaBackend.API.DTOs;
using SakilaBackend.API.Models;

namespace SakilaBackend.API.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<ActorDto, Actor>().ForMember(dest => dest.ActorId, opt => opt.Ignore());
            CreateMap<Actor, ActorDto>();

            CreateMap<FilmDto, Film>().ForMember(dest => dest.FilmId, opt => opt.Ignore());
            CreateMap<Film, FilmDto>();

            CreateMap<CategoryDto, Category>().ForMember(dest => dest.CategoryId, opt => opt.Ignore());
            CreateMap<Category, CategoryDto>();

            CreateMap<CustomerDto, Customer>().ForMember(dest => dest.CustomerId, opt => opt.Ignore());
            CreateMap<Customer, CustomerDto>();

            CreateMap<StaffDto, Staff>().ForMember(dest => dest.StaffId, opt => opt.Ignore());
            CreateMap<Staff, StaffDto>();
        }
    }
}