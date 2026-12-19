using AutoMapper;
using ZenBlog.Application.Features.Messages.Commands;
using ZenBlog.Application.Features.Messages.Result;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.Messages.Mappings;

public class MessageMappingProfile : Profile
{
    public MessageMappingProfile()
    {
        CreateMap<CreateMessageCommand, Message>().ReverseMap();
        CreateMap<UpdateMessageCommand, Message>().ReverseMap();
        CreateMap<Message, GetMessagesQueryResult>().ReverseMap();
        CreateMap<Message, GetMessageByIdQueryResult>().ReverseMap();
    }
}
