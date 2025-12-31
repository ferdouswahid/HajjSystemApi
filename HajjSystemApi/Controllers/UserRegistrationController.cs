using HajjSystemApi.Model;
using HajjSystemApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HajjSystemApi.Controllers
{
    [Route("api/v1/registration")]
    [ApiController]
    public class UserRegistrationController : ControllerBase
    {
        private readonly UserRegistrationService _service;

        public UserRegistrationController(UserRegistrationService service)
        {
            _service = service;
        }

    
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<UserRegistration>>> GetAllUsers()
        {
            var users = await _service.GetAllUsersAsync();
            return Ok(users);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<UserRegistration>> GetUser(int id)
        {
            var user = await _service.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

    
        [HttpPost]
        public async Task<ActionResult<UserRegistration>> CreateUser(UserRegistration userRegistration)
        {
            var newUser = await _service.CreateUserAsync(userRegistration);
            return Ok(newUser);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UserRegistration userRegistration)
        {
            if (id != userRegistration.id)
            {
                return BadRequest();
            }

    
            var uUser = await _service.UpdateUserAsync(userRegistration);
            return Ok(uUser);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var success = await _service.DeleteUserAsync(id);
            if (!success)
            {
                return NotFound();
            }
            return Ok();
        }
    }
}
 