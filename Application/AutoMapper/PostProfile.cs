using Abstractions.InputOutput.Post;
using Application.Features.Posts.Commands.Create;
using AutoMapper;
using Domain.Entities;

namespace Application.AutoMapper;

public class PostProfile : Profile
{
    public PostProfile()
    {

    CreateMap<CreatePostInput, PostEntity>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid()))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src =>src.Title))
            .ForMember(dest => dest.Content, opt => opt.MapFrom(src => src.Content))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

        CreateMap<PostEntity, PostOutput>();
    }
}
