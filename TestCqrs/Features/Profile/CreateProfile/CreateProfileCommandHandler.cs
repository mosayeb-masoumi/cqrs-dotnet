using MediatR;
using TestCqrs.Dtos;
using TestCqrs.Services.ProfileService;

namespace TestCqrs.Features.Profile.CreateProfile
{
    public class CreateProfileCommandHandler : IRequestHandler<CreateProfileCommand, ProfileDto?>
    {
        private readonly IProfileService _service;
        public CreateProfileCommandHandler(IProfileService service)
        {
            _service = service;
        }
        public async Task<ProfileDto?> Handle(CreateProfileCommand request, CancellationToken cancellationToken)
        {
            var profileDto = new ProfileDto{Name = request.Name , Age = request.Age};
            return  await _service.AddAsync(profileDto);

        }
    }
}