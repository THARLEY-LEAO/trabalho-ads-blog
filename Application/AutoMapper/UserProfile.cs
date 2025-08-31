using Abstractions.InputOutput.User;
using Application.Features.Posts.Commands.Create;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.Extensions;
using System.Data;

namespace Application.AutoMapper
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<RegisterUserInput, UserEntity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
            .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.Password.HashPassword()))
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => RoleEnum.Customer));

        }
    }
}