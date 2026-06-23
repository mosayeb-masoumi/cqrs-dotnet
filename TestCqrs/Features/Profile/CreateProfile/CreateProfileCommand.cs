using MediatR;
using TestCqrs.Dtos;

namespace TestCqrs.Features.Profile.CreateProfile
{
    public record CreateProfileCommand(string Name , int Age): IRequest<ProfileDto>;
}