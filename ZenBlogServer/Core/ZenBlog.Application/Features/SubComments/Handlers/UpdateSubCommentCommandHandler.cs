using AutoMapper;
using MediatR;
using ZenBlog.Application.Base;
using ZenBlog.Application.Contracts.Persistence;
using ZenBlog.Application.Features.SubComments.Commands;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.SubComments.Handlers;

public class UpdateSubCommentCommandHandler(IRepository<SubComment> _repository, IMapper _mapper, IUnitOfWork _unitOfWork) : IRequestHandler<UpdateSubCommentCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(UpdateSubCommentCommand request, CancellationToken cancellationToken)
    {
        var subComment = await _repository.GetByIdAsync(request.Id);
        if (subComment is null)
        {
            return BaseResult<object>.NotFound("SubComment is not found.");
        }
        _mapper.Map(request, subComment);
        _repository.Update(subComment);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("SubComment successfully updated.");
    }
}
