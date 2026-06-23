using MediatR;

namespace TestCqrs.Features.Profile.DeleteProfile
{
  public record DeleteProfileCommand(int id) : IRequest<bool>; 
}