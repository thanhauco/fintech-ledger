[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/v1/[controller]")]
public class UsersController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        // Return user list
        return Ok();
    }
}