using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ZenBlog.Application.Features.Messages.Commands;
using ZenBlog.Application.Features.Messages.Queries;

namespace ZenBlog.Application.Features.Messages.Endpoints;

public static class MessageEndpoints
{
    public static void RegisterMessageEndpoints(this IEndpointRouteBuilder app)
    {
        var messages = app.MapGroup("/messages").WithTags("Messages");

        messages.MapGet(string.Empty, async (IMediator _mediator) =>
        {
            var response = await _mediator.Send(new GetMessagesQuery());
            return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
        });

        messages.MapGet("{id}", async (Guid id, IMediator _mediator) =>
        {
            var response = await _mediator.Send(new GetMessageByIdQuery(id));
            return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
        });

        messages.MapPost(string.Empty, async (CreateMessageCommand command, IMediator _mediator) =>
        {
            var response = await _mediator.Send(command);
            return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
        });

        messages.MapPut(string.Empty, async (UpdateMessageCommand command, IMediator _mediator) =>
        {
            var response = await _mediator.Send(command);
            return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
        });

        messages.MapDelete("{id}", async (Guid id, IMediator _mediator) =>
        {
            var response = await _mediator.Send(new RemoveMessageCommand(id));
            return response.IsSuccess ? Results.Ok(response) : Results.BadRequest(response);
        });
    }
}
