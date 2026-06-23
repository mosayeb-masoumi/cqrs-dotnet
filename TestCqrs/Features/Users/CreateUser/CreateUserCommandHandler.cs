using MediatR;
using TestCqrs.Dtos;
using TestCqrs.Services;

namespace TestCqrs.Features.Users.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {
        private readonly IUserService _service;
        public CreateUserCommandHandler(IUserService service)
        {
            _service = service;
        }
        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var userDto = new UserDto{Name = request.Name , Level = request.Level};
            return await _service.AddAsync(userDto);
        }
    }
}