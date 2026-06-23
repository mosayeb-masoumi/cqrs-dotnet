using MediatR;
using TestCqrs.Dtos;
using TestCqrs.Services;

namespace TestCqrs.Features.Users.GetUserById
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto>
    {
        private readonly IUserService _service;
        public GetUserByIdQueryHandler(IUserService service)
        {
            _service = service;
        }
        public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetByIdAsync(request.Id);
        }
    }
}