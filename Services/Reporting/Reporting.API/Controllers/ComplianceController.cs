[Authorize(Roles = "Auditor")]
public class ComplianceController : ControllerBase
{
    [HttpGet("sox")]
    public IActionResult GetSoxReport()
    {
        return Ok(_generator.GenerateSox());
    }
}