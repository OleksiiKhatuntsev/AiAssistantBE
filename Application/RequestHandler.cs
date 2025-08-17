namespace Application;

using AutoGen.Core;
using Domain.Interfaces.Application;
using Domain.Interfaces.Infrastructure;
using Domain.Interfaces.Infrastructure.Repositories;
using Domain.Models.ViewModels;

public class RequestHandler(
    IPromptResponseRepository promptResponseRepository,
    IPromptItemRepository promptItemRepository,
    IPromptBuilder promptBuilder,
    IGeminiWebService geminiWebService) : IRequestHandler
{
    public async Task<IMessage> HandleRequestAsync(
        PromptPostViewModel prompt)
    {
        var promptItems =
            (await promptItemRepository.GetPromptItemsAsync(prompt.PromptId))
            .ToList()
            .OrderBy(x => x.PromptIndexNumber);

        var promptResponse =
            await promptResponseRepository.GetPromptResponseAsync(
                prompt.PromptId
            );

        var promptParameters = prompt.Parameters.Split('^');

        var resultPromptRequest =
            promptBuilder.BuildPrompt(promptParameters, promptItems);

        var response = await geminiWebService.SendRequest(
            resultPromptRequest,
            promptResponse.ResponseText
        );

        return response;
    }
}
