using MediatR;
using TestCqrs.Dtos;

namespace TestCqrs.Features.Profile.UpdateProfile
{
    public record UpdateProfileCommand(int Id , string Name , int Age): IRequest<bool>;
}