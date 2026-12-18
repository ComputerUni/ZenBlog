using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ZenBlog.Application.Features.ContactInfos.Queries;

namespace ZenBlog.Application.Features.ContactInfos.Endpoints;

public static class ContactInfoEndpoints
{
    public static void RegisterContactInfoEndpoints(this IEndpointRouteBuilder app)
    {
        var contactInfos = app.MapGroup("/contactInfos").WithTags("ContactInfos");

        contactInfos.MapGet(string.Empty, async (IMediator _mediator) =>
        {
            var response = await _mediator.Send(new GetContactInfosQuery());
            return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
        });

        contactInfos.MapGet("{id}", async (Guid id, IMediator _mediator) =>
        {
            var response = await _mediator.Send(new GetContactInfoByIdQuery(id));
            return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
        });
    }
}
