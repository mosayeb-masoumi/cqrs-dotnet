using MediatR;
using TestCqrs.Dtos;

namespace TestCqrs.Features.Users.UpdateUser
{
    public record UpdateUserCommand(int Id, string Name , int Lelel) : IRequest<bool>;
    
}