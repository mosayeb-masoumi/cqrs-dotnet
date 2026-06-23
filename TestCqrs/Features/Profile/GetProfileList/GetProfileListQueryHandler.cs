using MediatR;
using TestCqrs.Dtos;
using TestCqrs.Services.ProfileService;

namespace TestCqrs.Features.Profile.GetProfileList
{
    public class GetProfileListQueryHandler : IRequestHandler<GetProfileListQuery, IEnumerable<ProfileDto>>
    {
        private readonly IProfileService _service;
        public GetProfileListQueryHandler(IProfileService service)
        {
            _service = service;
        }
        public async Task<IEnumerable<ProfileDto>> Handle(GetProfileListQuery request, CancellationToken cancellationToken)
        {
            return  await _service.GetAllAsync();
        }
    }
}