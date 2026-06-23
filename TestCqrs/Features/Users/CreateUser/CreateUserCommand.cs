using MediatR;
using TestCqrs.Dtos;

namespace TestCqrs.Features.Users.CreateUser
{
    // public class CreateUserCommand: IRequest<UserDto>
    // {
    //     public string Name {get; set;}
    //     public int Level {get; set;}
    // }

    public record CreateUserCommand(string Name , int Level): IRequest<UserDto>;
}