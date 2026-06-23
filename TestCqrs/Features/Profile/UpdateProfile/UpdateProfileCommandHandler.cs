using MediatR;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using TestCqrs.Dtos;
using TestCqrs.Services.ProfileService;

namespace TestCqrs.Features.Profile.UpdateProfile
{
    public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, bool>
    {
        private readonly IProfileService _service;
        public UpdateProfileCommandHandler(IProfileService service)
        {
            _service = service;
        }
        public async Task<bool> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            var ProfileDto = new ProfileDto
            {
                Name = request.Name,
                Age = request.Age
            };

            return await _service.UpdateAsync(request.Id ,ProfileDto);
        }
    }
}