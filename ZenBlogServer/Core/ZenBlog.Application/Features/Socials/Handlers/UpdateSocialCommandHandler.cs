using AutoMapper;
using MediatR;
using ZenBlog.Application.Base;
using ZenBlog.Application.Contracts.Persistence;
using ZenBlog.Application.Features.Socials.Commands;
using ZenBlog.Domain.Entities;

namespace ZenBlog.Application.Features.Socials.Handlers;

public class UpdateSocialCommandHandler(IRepository<Social> _repository, IMapper _mapper, IUnitOfWork _unitOfWork) : IRequestHandler<UpdateSocialCommand, BaseResult<object>>
{
    public async Task<BaseResult<object>> Handle(UpdateSocialCommand request, CancellationToken cancellationToken)
    {
        var social = await _repository.GetByIdAsync(request.Id);
        if(social is null)
        {
            return BaseResult<object>.NotFound("Social is not found.");
        }

        _mapper.Map(request, social);
        _repository.Update(social);
        await _unitOfWork.SaveChangesAsync();
        return BaseResult<object>.Success("Social updated successfully.");
    }
}
