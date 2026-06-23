using MediatR;
using TestCqrs.Dtos;

namespace TestCqrs.Features.Profile.GetProfileById
{
    public record GetProfileByIdQuery(int Id): IRequest<ProfileDto>;
}