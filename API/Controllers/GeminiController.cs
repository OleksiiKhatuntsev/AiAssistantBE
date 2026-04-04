namespace Api.Controllers;

using Domain.Interfaces.Application;
using Domain.Interfaces.Infrastructure;
using Domain.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/[controller]/[action]")]
public class GeminiController(
    IRequestHandler requestHandler)
: Controller
{
    [HttpPost]
    public async Task<IActionResult> Index(
        [FromBody] PromptPostViewModel prompt)
    {
        var response = await requestHandler.HandleRequestAsync(prompt);
        return this.Ok(response);
    }
}