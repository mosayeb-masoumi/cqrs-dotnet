using MediatR;

namespace TestCqrs.Features.Users.DeleteUser
{
    // public class DeleteUserCommand: IRequest<bool>
    // {
        
    // }
    public record DeleteUserCommand(int Id): IRequest<bool>;
}