using HotelManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagement.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AiController : ControllerBase
{
    private readonly AiSevice _aiService;

    public AiController(AiSevice aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("ask")]
    public async Task<IActionResult> AskAi(string prompt, string systemPrompt)
    {
        var response = await _aiService.GenerateResponseAsync(prompt, systemPrompt,null,true);
        return Ok(response);
    }
}
