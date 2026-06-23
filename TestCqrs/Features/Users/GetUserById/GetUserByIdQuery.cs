using MediatR;
using TestCqrs.Dtos;

namespace TestCqrs.Features.Users.GetUserById
{
    public record GetUserByIdQuery(int Id): IRequest<UserDto>;
}