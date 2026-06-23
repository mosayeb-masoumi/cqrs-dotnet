using MediatR;
using TestCqrs.Dtos;
using TestCqrs.Services.ProfileService;

namespace TestCqrs.Features.Profile.GetProfileById
{
    public class GetProfileByIdQueryHandler : IRequestHandler<GetProfileByIdQuery, ProfileDto?>
    {
        private readonly IProfileService _service;
        public GetProfileByIdQueryHandler(IProfileService service)
        {
           _service = service;
        }
        public async Task<ProfileDto?> Handle(GetProfileByIdQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetByIdAsync(request.Id);
        }
    }
}
