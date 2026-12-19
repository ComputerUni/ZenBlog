using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ZenBlog.Application.Features.Socials.Commands;
using ZenBlog.Application.Features.Socials.Queries;

namespace ZenBlog.Application.Features.Socials.Endpoints;

public static class SocialEndpoints
{
    public static void RegisterSocialEndpoints(this IEndpointRouteBuilder app)
    {
        var socials = app.MapGroup("/socials").WithTags("Socials");

        socials.MapGet(string.Empty, async (IMediator _mediator) =>
        {
            var response = await _mediator.Send(new GetSocialsQuery());
            return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
        });

        socials.MapGet("{id}", async (Guid id, IMediator _mediator) =>
        {
            var response = await _mediator.Send(new GetSocialByIdQuery(id));
            return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
        });

        socials.MapPost(string.Empty, async (CreateSocialCommand command, IMediator _mediator) =>
        {
            var response = await _mediator.Send(command);
            return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
        });

        socials.MapPut(string.Empty, async (UpdateSocialCommand command, IMediator _mediator) =>
        {
            var response = await _mediator.Send(command);
            return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
        });

        socials.MapDelete("{id}", async (Guid id, IMediator _mediator) =>
        {
            var response = await _mediator.Send(new RemoveSocialCommand(id));
            return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
        });
    }
}
