using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.Api.UI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TestController : ControllerBase
{
    
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("API is working!");
    }

    [HttpPost]
    public IActionResult AddNew()
    {
        return Ok("AddNew method called!");
    }
}
