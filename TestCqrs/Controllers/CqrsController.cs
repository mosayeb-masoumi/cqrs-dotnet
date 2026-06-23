using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestCqrs.Features.Users.CreateUser;
using TestCqrs.Features.Users.DeleteUser;
using TestCqrs.Features.Users.GetUserById;
using TestCqrs.Features.Users.GetUserList;
using TestCqrs.Features.Users.UpdateUser;
using TestCqrs.Services;
namespace TestCqrs.Controllers
{
   [ApiController]
   [Route("api/[controller]")] 
   public class CqrsController: ControllerBase
    {
        private readonly ISender _sender;
         public CqrsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _sender.Send(new GetAllUsersQuery());
            return Ok(users);
            
        }
         [HttpGet("GetUserBuId/{id}")]
         public async Task<IActionResult> GetById(int id)
         {
            var userDto =  await _sender.Send(new GetUserByIdQuery(id));
        
            return userDto == null ? NotFound(): Ok(userDto);
         }

         [HttpPost("PostUser")]
         public async Task<IActionResult> Create(string name , int level)
         {
            var user = await _sender.Send(new CreateUserCommand(name ,level));
             return CreatedAtAction(nameof(GetById), new { id = user.Id}, user);
         }

          [HttpDelete("RemoveUser/{id}")]
         public async Task<IActionResult> Remove(int id)
         {
            var result = await _sender.Send(new DeleteUserCommand(id));

            return result == true ? NoContent(): BadRequest();
         }

          [HttpPut("Update/{id}")]
         public async Task<IActionResult> Update(int id , string name , int level)
        {


            var result = await _sender.Send(new UpdateUserCommand(id , name ,level));
            return result == true ? NoContent() : NotFound();
        }
        
    }
}