using MediatR;
using TestCqrs.Dtos;

namespace TestCqrs.Features.Users.GetUserList
{
//     public class GetUserListQuery: IRequest<IEnumerable<UserDto>>
//     {
        
//     }
    public record GetAllUsersQuery(): IRequest<IEnumerable<UserDto>>;
}