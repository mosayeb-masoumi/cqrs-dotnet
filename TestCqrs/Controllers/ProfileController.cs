using MediatR;
using Microsoft.AspNetCore.Mvc;
using TestCqrs.Features.Profile.CreateProfile;
using TestCqrs.Features.Profile.DeleteProfile;
using TestCqrs.Features.Profile.GetProfileById;
using TestCqrs.Features.Profile.GetProfileList;
using TestCqrs.Features.Profile.UpdateProfile;
namespace TestCqrs.Controllers
{
   [ApiController]
   [Route("api/[controller]")] 
   public class ProfileController : ControllerBase
    {
        private readonly ISender _sender;
        public ProfileController(ISender sender)
        {
            _sender = sender;
        }

      [HttpGet("GetAll")]
      public async Task<IActionResult> GetAllAsync()
        {
            var users = await _sender.Send(new GetProfileListQuery());
            return Ok(users);
        }

      [HttpGet("GetProfileById/{id}")]
      public async Task<IActionResult> GetById(int id)
        {
            var profileDto = await _sender.Send(new GetProfileByIdQuery(id));
            return profileDto != null ? Ok(profileDto): NotFound();
        }

      [HttpPost("PostProfile")]
       public async Task<IActionResult> Create(string name , int age)
        {
            var profileDto = await _sender.Send(new CreateProfileCommand(name , age));
             return CreatedAtAction(nameof(GetById), new { id = profileDto.Id}, profileDto);
        }

       [HttpDelete("RemoveUser/{id}")]
       public async Task<IActionResult> Delete(int id)
        {
            var result = await _sender.Send(new DeleteProfileCommand(id));
            return result==true? NoContent(): BadRequest();
        }

        
          [HttpPut("Update/{id}")]
         public async Task<IActionResult> Update(int id , string name , int age)
        {


            var result = await _sender.Send(new UpdateProfileCommand(id , name ,age));
            return result == true ? NoContent() : NotFound();
        }

    }

}