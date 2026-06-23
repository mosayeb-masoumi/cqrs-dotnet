using MediatR;
using TestCqrs.Dtos;
using TestCqrs.Services;

namespace TestCqrs.Features.Users.UpdateUser
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
    {
        private readonly IUserService _service;
        public UpdateUserCommandHandler(IUserService service)
        {
            _service = service;
        }
        public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var userDto = new UserDto
            {
                Id = request.Id,
                Name = request.Name,
                Level = request.Lelel
            };
            return await _service.UpdateAsync(request.Id , userDto);
        }
    }
}
