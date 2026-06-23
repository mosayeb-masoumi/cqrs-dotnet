using MediatR;
using TestCqrs.Services;

namespace TestCqrs.Features.Users.DeleteUser
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly IUserService _service;
        public DeleteUserCommandHandler(IUserService service)
        {
            _service = service;
        }
        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            return await _service.DeleteAsync(request.Id);
        }
    }
}