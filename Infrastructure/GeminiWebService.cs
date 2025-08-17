namespace Infrastructure;

using AutoGen.Core;
using AutoGen.Gemini;
using Domain.Interfaces;
using Microsoft.Extensions.Configuration;

public class GeminiWebService(IConfiguration configuration) : IGeminiWebService
{
    public async Task<IMessage> MakeRequest()
    { 
        var apiKey = configuration["GOOGLE_GEMINI_API_KEY"];
        if (apiKey is null)
        {
            Console.WriteLine("Set GOOGLE_GEMINI_API_KEY environment variable.");
            return null;
        }

        var geminiAgent = new GeminiChatAgent(
                name: "gemini",
                model: "gemini-2.5-flash",
                apiKey: apiKey,
                systemMessage: "You are a helpful C# engineer…")
            .RegisterMessageConnector()
            .RegisterPrintMessage();

        var reply = await geminiAgent.SendAsync("Write C# code for Fibonacci.");
        return reply;
    }
}