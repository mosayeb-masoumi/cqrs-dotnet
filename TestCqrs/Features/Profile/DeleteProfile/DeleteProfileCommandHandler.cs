using MediatR;
using TestCqrs.Services.ProfileService;

namespace TestCqrs.Features.Profile.DeleteProfile
{
    public class DeleteProfileCommandHandler : IRequestHandler<DeleteProfileCommand, bool>
    {
        private readonly IProfileService _service;
        public DeleteProfileCommandHandler(IProfileService service)
        {
           _service = service;
        }
        public async Task<bool> Handle(DeleteProfileCommand request, CancellationToken cancellationToken)
        {
            return await _service.DeleteAsync(request.id);
        }
    }
}