using AutoMapper;
using ZenBlog.Application.Features.Socials.Commands;
using ZenBlog.Application.Features.Socials.Result;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.Socials.Mappings;

public class SocialMappingProfile : Profile
{
    public SocialMappingProfile()
    {
        CreateMap<CreateSocialCommand, Social>().ReverseMap();
        CreateMap<UpdateSocialCommand, Social>().ReverseMap();
        CreateMap<Social, GetSocialsQueryResult>().ReverseMap();
        CreateMap<Social, GetSocialByIdQueryResult>().ReverseMap();
    }
}
