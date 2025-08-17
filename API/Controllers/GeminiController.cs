namespace Api.Controllers;

using Domain.Interfaces;
using Infrastructure;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/[controller]")]
public class GeminiController(IGeminiWebService geminiWebService)
{
    [HttpGet]
    public async Task<string> Index()
    {
        return (await geminiWebService.MakeRequest()).ToString();
    }
}