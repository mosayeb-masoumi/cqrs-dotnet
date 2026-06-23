using MediatR;
using TestCqrs.Dtos;
using TestCqrs.Services;

namespace TestCqrs.Features.Users.GetUserList
{
    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, IEnumerable<UserDto>>
    {
        private readonly IUserService _service;
        public GetAllUsersQueryHandler(IUserService service)
        {
            _service = service;
        }
        public async Task<IEnumerable<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetAllAsync();
        }
    }
}