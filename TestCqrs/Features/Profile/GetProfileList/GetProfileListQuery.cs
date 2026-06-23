using MediatR;
using TestCqrs.Dtos;

namespace TestCqrs.Features.Profile.GetProfileList
{
    public record GetProfileListQuery() : IRequest<IEnumerable<ProfileDto>>;
}