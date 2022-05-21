[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/v1/[controller]")]
public class RolesController : ControllerBase
{
    // CRUD for roles
}