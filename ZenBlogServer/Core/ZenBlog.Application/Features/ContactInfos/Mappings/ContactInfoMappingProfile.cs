using AutoMapper;
using ZenBlog.Application.Features.ContactInfos.Result;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.ContactInfos.Mappings;

public class ContactInfoMappingProfile : Profile
{
    public ContactInfoMappingProfile()
    {
        CreateMap<ContactInfo, GetContactInfosQueryResult>().ReverseMap();
    }
}
