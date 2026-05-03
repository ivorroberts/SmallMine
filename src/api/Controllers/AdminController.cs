using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmergencyDuress.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    [Authorize(Roles = "admin")]
    [HttpGet("data")]
    public IActionResult GetAdminData()
    {
        return Ok(new
        {
            message = "Only accessible to users with admin role",
            utcTimestamp = DateTime.UtcNow
        });
    }
}
